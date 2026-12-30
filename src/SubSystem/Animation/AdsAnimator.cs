using EFT;
using EFT.Animations;
using HarmonyLib;
using RealismCommonLib.Utils;
using StanceOverhaul.SubSystem.Aiming;
using UnityEngine;
using static RealismCommonLib.Plugin;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem.Animator
{
    /// <summary>
    /// ADS kick tuning for one weapon class. Axes match the springs: rotation x pitch, y roll, z yaw; position in the weapon root's parent space.
    /// </summary>
    internal struct AdsKickProfile
    {
        /// <summary>ADS progress (0-1) the kick fires at.</summary>
        public float Threshold;
        /// <summary>Rotation kick per axis, degrees per tick.</summary>
        public Vector3 Rotation;
        /// <summary>Position kick per axis, metres per tick.</summary>
        public Vector3 Position;
    }

    /// <summary>
    /// Alt aim only, except that anything can use the kick springs through Kick. Owns two things the patches call into directly:
    /// - the ADS kick: a recoil-like kick near the end of ADS in, as the stock seats. Two impulse-only springs with the stance springs' tuning,
    ///   applied by hand right after EFT's recoil step (PostRecoilPosePatch -> ApplyAdsKickToPose) the same way EFT applies hand recoil,
    ///   so alt aim treats the kick as recoil;
    /// - EFT's ADS sway push, re-rolled and applied per physics tick (SpringUpdatePatch -> ApplyAimSwayTick).
    /// </summary>
    public class AdsAnimator : ISubSystem
    {
        private const float MinAltAimWeight = 0.05f;
        private const float KickRandomMin = 0.96f; //this should be increase by stamina depletion and health state
        private const float ApplySqrThreshold = 1e-12f;

        // EFT's ADS sway (see SetAimSwayStrength, RerollAimSway): strength every gun gets before weight is added,
        // and the low end of the roll as a share of AimSwayMax. The max end has the larger magnitude on every axis
        // (defaults (-1, 3, -3)), so a share of it keeps each axis's sign
        private const float AimSwayMinShareOfMax = 0.95f;
        // seconds the push lasts before weight is added, see SetAimSwayStrength
        private const float AimSwayBaseDuration = 0.088f;
        private const float AimSwayBaseStrength = 0.04f;

        private static readonly AccessTools.FieldRef<ProceduralWeaponAnimation, float> _compensatoryScale =
            AccessTools.FieldRefAccess<ProceduralWeaponAnimation, float>("_compensatoryScale");
        private static readonly AccessTools.FieldRef<ProceduralWeaponAnimation, float> _aimSwayStrength =
            AccessTools.FieldRefAccess<ProceduralWeaponAnimation, float>("_aimSwayStrength");
        private static readonly AccessTools.FieldRef<ProceduralWeaponAnimation, Vector3> _aimSwayDirection =
            AccessTools.FieldRefAccess<ProceduralWeaponAnimation, Vector3>("_aimSwayDirection");
        private static readonly AccessTools.FieldRef<ProceduralWeaponAnimation, Player.ValueBlender> _aimSwayBlender =
            AccessTools.FieldRefAccess<ProceduralWeaponAnimation, Player.ValueBlender>("_aimSwayBlender");

        // multipliers on the stance spring tuning, applied after the stance clamps
        private const float KickSpringDampingMultiplier = 1.05f;
        private const float KickSpringReturnSpeedMultiplier = 0.5f;

        private static readonly AdsKickProfile RifleProfile = new AdsKickProfile
        {
            Threshold = 0.25f,
            Rotation = new Vector3(-0.1f, -1f, 0f),
            Position = new Vector3(0f, -0.0023f, 0f),
        };

        private static readonly AdsKickProfile PistolProfile = new AdsKickProfile
        {
            Threshold = 0.5f,
            Rotation = new Vector3(-0.1f, 0, 0f), //TODO: for now it just interferes with pistol ADS, the animation curve already does these. Should implement with balance stat instead, dip if front heavy etc
            Position = Vector3.zero,
        };

        private static AdsKickProfile CurrentProfile => WeaponStateInstance.TreatAsPistol ? PistolProfile : RifleProfile;

        private readonly StanceAimSystem _aimSystem;
        private bool _armed = true;
        // our roll of EFT's ADS sway push, applied per physics tick by ApplyAimSwayTick
        private Vector3 _aimSwayPush;

        // the kick springs. Stepped and reset by SpringUpdatePatch / SpringResetPatch, applied by ApplyAdsKickToPose, not through SpringGetPatch
        public InterpolatedSpring AdsPositionSpring { get; }
        public InterpolatedSpring AdsRotationSpring { get; }

        public AdsAnimator(StanceAimSystem aimSystem)
        {
            _aimSystem = aimSystem;
            AdsPositionSpring = new InterpolatedSpring(CloneAsImpulseSpring(PlayerStateInstance.PWA.HandsContainer.HandsPosition));
            AdsRotationSpring = new InterpolatedSpring(CloneAsImpulseSpring(PlayerStateInstance.PWA.HandsContainer.HandsRotation));
        }

        // the clone copies EFT's live state (Zero, Current, Velocity, pending forces). Clear it all so the spring rests at exactly 0
        private static Spring CloneAsImpulseSpring(Spring source)
        {
            Spring spring = Cloner.ShallowClone(source);
            spring.Zero = Vector3.zero;
            spring.Current = Vector3.zero;
            spring.Velocity = Vector3.zero;
            spring.ForceAccumulator = Vector3.zero;
            spring.ForceAccumulatorLimitless = Vector3.zero;
            spring._update = false;
            spring.InputIntensity = 1f;
            return spring;
        }

        public void RunOnAwake()
        {
            _armed = true;
            // StatsSystem is subscribed before this (it awakes first), so the effective weight is already this weapon's
            WeaponStateInstance.OnWeaponStateChangedFc += SetAimSwayStrength;
            RealismCommonLib.Events.PlayerEvents.AimStateChanged += RerollAimSway;
        }

        public void RunOnDestroy()
        {
            WeaponStateInstance.OnWeaponStateChangedFc -= SetAimSwayStrength;
            RealismCommonLib.Events.PlayerEvents.AimStateChanged -= RerollAimSway;
        }

        /// <summary>
        /// Replaces EFT's ADS sway strength and duration with stance stats based on effective weight.
        /// Strength: _aimSwayStrength (vanilla InverseLerp(3, 7, weight * (1 - ergo/100)), PWA L958).
        /// Duration: EFT fades the push in over 1 / _aimSwayBlender.Speed seconds, Speed = SwayFalloff / _aimingSpeed (L957), so faster-aiming,
        /// lighter guns got the longer, softer push. Inverted here: heavier guns push for longer, lighter ones are short and snappy.
        /// Common lib raises the event from its UpdateWeaponVariables postfix, after EFT's writes. Alt aim only, applied on the next weapon update.
        /// </summary>
        private void SetAimSwayStrength(Player.FirearmController fc)
        {
            ProceduralWeaponAnimation? pwa = PlayerStateInstance?.PWA;
            if (pwa == null || !PluginConfig.EnableAltAim.Value) return;

            // no ADS sway for pistols. 0 also stops EFT rolling and feeding it in
            if (WeaponStateInstance.TreatAsPistol)
            {
                _aimSwayStrength(pwa) = 0f;
                return;
            }

            var stats = StanceControllerInstance.StatsHandlerInstance;
            _aimSwayStrength(pwa) = stats.GetAimSwayStrength(AimSwayBaseStrength);
            // SwayFalloff kept as EFT's overall scale (1 by default)
            _aimSwayBlender(pwa).Speed = pwa.SwayFalloff / stats.GetAimSwayDuration(AimSwayBaseDuration);
        }

        /// <summary>
        /// EFT rolls a sway push on every ADS in the IsAiming setter (PWA L261-265): _aimSwayStrength * IntensityByPoseLevel * Random.Range(AimSwayMin, AimSwayMax).
        /// The default range is wide and alt aim keeps the camera still, so the swing differs a lot from one ADS to the next.
        /// Re-rolled with the low end raised to AimSwayMinShareOfMax of the max, scaled by the ADS Sway Strength config.
        /// EFT adds its push once per rendered frame (LerpCamera L1807-1813), so the sway grew with FPS. Under alt aim EFT's push is
        /// zeroed and ours is added once per physics tick instead (ApplyAimSwayTick), so it's the same at any frame rate.
        /// Common lib raises AimStateChanged once PWA is aiming, so after EFT's roll. If it reports a frame late, that frame uses EFT's push.
        /// </summary>
        private void RerollAimSway()
        {
            ProceduralWeaponAnimation? pwa = PlayerStateInstance?.PWA;
            if (pwa == null) return;

            // zero means no new EFT roll since we took the last one over (blindfire toggles raise the event without one)
            if (_aimSwayDirection(pwa) == Vector3.zero) return;

            _aimSwayPush = Vector3.zero;

            // EFT only rolls when the strength is above 0. Vanilla aim keeps EFT's own push
            if (!pwa.IsAiming || !StanceControllerInstance.CanMoveGunToCamera || _aimSwayStrength(pwa) <= 0f) return;

            Vector3 max = pwa.AimSwayMax;
            Vector3 min = max * AimSwayMinShareOfMax;
            _aimSwayPush = _aimSwayStrength(pwa) * PluginConfig.AimSwayModifier.Value * pwa.IntensityByPoseLevel * new Vector3(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y),
                Random.Range(min.z, max.z));
            _aimSwayDirection(pwa) = Vector3.zero;
        }

        // once per physics tick, from SpringUpdatePatch, just before EFT steps SwaySpring. Same conditions and fade as LerpCamera's push
        public void ApplyAimSwayTick(ProceduralWeaponAnimation pwa)
        {
            if (_aimSwayPush == Vector3.zero || !pwa.IsAiming || _aimSwayStrength(pwa) <= 0f) return;

            float fade = _aimSwayBlender(pwa).Value;
            if (fade > 0f)
                pwa.HandsContainer.SwaySpring.ApplyVelocity(_aimSwayPush * fade);
        }

        public void RunOnUpdate(float deltaTime)
        {
            // stance spring tuning, so weight and ergo work as they do for stances. Multipliers come after the stance clamps
            var stats = StanceControllerInstance.StatsHandlerInstance;
            float damping = stats.GetSpringDamping() * KickSpringDampingMultiplier;
            float returnSpeed = stats.GetSpringReturnSpeed() * KickSpringReturnSpeedMultiplier;

            AdsPositionSpring.Damping = damping;
            AdsRotationSpring.Damping = damping;
            AdsPositionSpring.ReturnSpeed = returnSpeed;
            AdsRotationSpring.ReturnSpeed = returnSpeed;
        }

        // after MoveGunToCamera, so the progress is this frame's. The kick is used on the next spring tick
        public void CheckForKick(ProceduralWeaponAnimation pwa)
        {
            if (pwa == null || !PlayerStateInstance.WeaponIsReady)
            {
                _armed = true;
                return;
            }

            float progress = _aimSystem.AdsProgress;
            float threshold = WeaponStateInstance.TreatAsPistol ? CurrentProfile.Threshold : StanceControllerInstance.StatsHandlerInstance.GetAdsKickThreshold(CurrentProfile.Threshold);

            // progress only rises while aiming, so this fires once per ADS in. Rearms after ADS out once the gun is back below the kick point
            if (!pwa.IsAiming && progress < threshold)
                _armed = true;

            if (!_armed || !pwa.IsAiming || progress < threshold)
                return;

            _armed = false;

            if (_aimSystem.AltAimWeight < MinAltAimWeight)
                return;

            // no stock to seat into the shoulder (pistols, folded stocks), so no position kick
            Vector3 position = WeaponStateInstance.HasShoulderContact ? CurrentProfile.Position : Vector3.zero;
            Kick(pwa, CurrentProfile.Rotation, position);
        }

        /// <summary>
        /// One push on the kick springs. Axes and units as in AdsKickProfile.
        /// </summary>
        public void Kick(ProceduralWeaponAnimation pwa, Vector3 rotation, Vector3 position)
        {
            var stats = StanceControllerInstance.StatsHandlerInstance;

            // lighter, higher-ergo guns kick less
            Vector3 rotationKick = new Vector3(
                stats.GetAdsKickModifier(rotation.x),
                stats.GetAdsKickModifier(rotation.y),
                stats.GetAdsKickModifier(rotation.z));
            Vector3 positionKick = new Vector3(
                stats.GetAdsKickModifier(position.x),
                stats.GetAdsKickModifier(position.y),
                stats.GetAdsKickModifier(position.z));

            AdsRotationSpring.AddAccelerationLimitless(Vector3.Scale(rotationKick, RandomScale()) * pwa.IntensityByPoseLevel);
            AdsPositionSpring.AddAccelerationLimitless(Vector3.Scale(positionKick, RandomScale()) * pwa.IntensityByPoseLevel);
        }

        private static Vector3 RandomScale()
        {
            return new Vector3(Random.Range(KickRandomMin, 1f), Random.Range(KickRandomMin, 1f), Random.Range(KickRandomMin, 1f));
        }

        // from PostRecoilPosePatch, right after EFT's recoil step. Same maths as EFT's hand recoil in ApplyComplexRotation, on its deferred pose
        public void ApplyAdsKickToPose(ProceduralWeaponAnimation pwa, ref Vector3 position, ref Quaternion rotation)
        {
            if (StanceControllerInstance.IsInThirdPerson || pwa.IsMountedState)
                return;

            Vector3 positionOffset = AdsPositionSpring.Get();
            Vector3 rotationOffset = AdsRotationSpring.Get();

            // like position recoil in ApplyPosition: the pivots below are attached to the root, so translating first is the same
            if (positionOffset.sqrMagnitude > ApplySqrThreshold)
                position += pwa.HandsContainer.WeaponRootAnim.parent.TransformVector(positionOffset);

            if (rotationOffset.sqrMagnitude <= ApplySqrThreshold)
                return;

            float compensatoryScale = _compensatoryScale(pwa);
            if (compensatoryScale < 1f && pwa.ShotNeedsFovAdjustments)
            {
                rotationOffset.x = Mathf.Atan(Mathf.Tan(rotationOffset.x * Mathf.Deg2Rad) * compensatoryScale) * Mathf.Rad2Deg;
                rotationOffset.z = Mathf.Atan(Mathf.Tan(rotationOffset.z * Mathf.Deg2Rad) * compensatoryScale) * Mathf.Rad2Deg;
            }

            // EFT rotates the euler vector by the pose rotation before Euler(), copied as is (DeferredRotate)
            Vector3 pivot = position + rotation * pwa.HandsContainer.RecoilPivot;
            Quaternion kick = Quaternion.Euler(rotation * rotationOffset);
            rotation = kick * rotation;
            position = pivot + kick * (position - pivot);
        }
    }
}
