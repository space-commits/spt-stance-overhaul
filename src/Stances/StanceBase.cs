using RealismCommonLib.Events;
using RealismCommonLib.Utils;
using StanceOverhaul.SubSystem;
using StanceOverhaul.Enums;
using StanceOverhaul.Events;
using System;
using UnityEngine;
using static RealismCommonLib.Plugin;

namespace StanceOverhaul.Stances
{
    public abstract class StanceBase : IStance, IDisposable
    {
        public virtual EStanceType StanceType => EStanceType.None;
        public virtual EStanceStaminaType StaminaMode => EStanceStaminaType.Neutral;
        public virtual float StaminaRate => 0f;
        public virtual float WalkSpeedBonus => 1f;
        public virtual float SprintSpeedBonus => 1f;
        public virtual float SprintAccelBonus => 1f;
        public virtual float HipfireBonus => 1f;

        /// <summary>
        /// Multiplier on aiming in, for both alt aim and EFT's own. Only matters for stances whose effects apply while aiming.
        /// </summary>
        public virtual float AimSpeedBonus => 1f;

        public virtual bool CanDoTacSprint => false;
        public virtual bool RememberStance => false;
        public virtual float StanceHitShoulderThreshold => 0.1f;
        public virtual float StanceDampingModifier => 1f;
        public virtual float StanceReturnSpeedModifier => 1f;
        public virtual float MagazineReloadSpeedModifier => 1f;
        public virtual float TubeReloadSpeedModifier => 1f;
        public virtual float TopReloadSpeedModifier => 1f;
        public virtual float WeaponManipSpeedModifier => 1f;
        public virtual float RevolverReloadSpeedModifier => 1f;
        public virtual float PumpBoltSpeedModifier => 1f;

        public virtual bool BlocksFiring => true;

        /// <summary>
        /// The stance stays active while aiming instead of being put away. Use AimPositionScale/AimRotationScale
        /// to fade out the parts of the pose that get in the way of the sights.
        /// </summary>
        public virtual bool DoesNotCancelOnADS => false;

        /// <summary>
        /// While aiming, this stance's stamina, movement and reload effects are suspended (see StanceUtils.GetBonusStance).
        /// Only matters for stances that stay up through ADS.
        /// </summary>
        public virtual bool SuspendsBonusesWhileAiming => false;

        public virtual EStanceReloadType[] ReloadTypesThatPauseStance => [];

        public abstract Vector3Curve EnterPositionCurve { get; }
        public abstract Vector3Curve EnterRotationCurve { get; }
        public abstract Vector3Curve ExitPositionCurve { get; }
        public abstract Vector3Curve ExitRotationCurve { get; }

        public virtual Vector3Curve? PistolEnterPositionCurve { get; }
        public virtual Vector3Curve? PistolEnterRotationCurve { get; }
        public virtual Vector3Curve? PistolExitPositionCurve { get; }
        public virtual Vector3Curve? PistolExitRotationCurve { get; }

        /// <summary>
        /// Multiplier on EFT's aim speed while aiming during this stance's transition, so the camera doesn't follow
        /// the stance animation too closely. Time is how far the gun is through its current movement (0 = start, 1 = end).
        /// Doesn't affect alt aim, see <see cref="AltAimSpeedCurve"/>.
        /// </summary>
        public virtual AnimationCurve AimSpeedCurve { get; }
            = new AnimationCurve
            (
                new Keyframe { time = 0f, value = 0f },
                new Keyframe { time = 0.25f, value = 0f },
                new Keyframe { time = 0.5f, value = 0.1f },
                new Keyframe { time = 0.7f, value = 0.25f },
                new Keyframe { time = 0.85f, value = 0.5f },
                new Keyframe { time = 0.95f, value = 0.8f },
                new Keyframe { time = 1f, value = 1f }
            );

        /// <summary>
        /// Multiplier on alt aim speed (gun to camera) while aiming during this stance's transition.
        /// Time is how far the gun is through its current movement (0 = start, 1 = end).
        /// </summary>
        public virtual AnimationCurve AltAimSpeedCurve { get; }
            = new AnimationCurve
            (
                new Keyframe { time = 0f, value = 0f },
                new Keyframe { time = 0.25f, value = 0f },
                new Keyframe { time = 0.5f, value = 0.1f },
                new Keyframe { time = 0.7f, value = 0.25f },
                new Keyframe { time = 0.85f, value = 0.5f },
                new Keyframe { time = 0.95f, value = 0.8f },
                new Keyframe { time = 1f, value = 1f }
            );

        /// <summary>
        /// Multiplier on alt aim speed (gun back to rest) out of ADS, shared by all stances unless overridden.
        /// Time is how far the gun is through its current movement (0 = start, 1 = end). Keep the end value above 0,
        /// a stance held through ADS uses it for the whole return.
        /// Runs every frame in any stance, so reads the curve directly to avoid the copy GetCurve(name, axis) makes.
        /// </summary>
        public virtual AnimationCurve AltAimReturnSpeedCurve => CurveDrawer.GetCurve("alt_aim_return_speed")!.XCurve;

        /// <summary>
        /// Per-axis multiplier on this stance's pose while fully aimed, faded in/out with ADS.
        /// 1 = axis unchanged, 0 = axis removed while aiming.
        /// </summary>
        public virtual Vector3 AimPositionScale => Vector3.one;
        public virtual Vector3 AimRotationScale => Vector3.one;

        /// <summary>
        /// Position axes the stance keeps while aiming (AimPositionScale 1) that alt aim should treat as part of the aimed pose,
        /// bringing the sight to the camera from there. Default none: stance positions play out as authored, alt aim only corrects the base pose.
        /// </summary>
        public virtual Vector3 AltAimCorrectedPositionAxes => Vector3.zero;

        /// <summary>
        /// How far the outgoing stance must get toward idle (its IdleProximity) before this stance starts blending in.
        /// Called on the incoming stance with the outgoing stance's type, despite the parameter name,
        /// so "Blend Threshold: X" in a stance's config controls X -> this stance.
        /// 0 = this stance starts blending in right away, 1 = the outgoing stance fully exits first.
        /// </summary>
        public virtual float BlendIntoThreshold(EStanceType nextStance) { return 0.5f; }

        ///<summary>
        ///Speed of this stance when transitioning from another stance.
        ///</summary>
        public virtual float TransitionFromModifier(EStanceType? previousStance) { return 1f; }

        ///<summary>
        ///Speed of this stance when transitioning to another stance. Should be 1 if there is no next stance.
        ///</summary>
        public virtual float TransitionToSpeedModifier(EStanceType? nextStance) { return 1f; }

        public StanceBase()
        {
            ReloadEvents.WeaponStateReset += OnWeaponStateReset;
            ReloadEvents.CheckAmmo += OnCheckAmmo;
            ReloadEvents.ChamberCheck += OnCheckChamber;
            ReloadEvents.Rechamber += OnRechamber;
            ReloadEvents.MagReload += OnMagReload;
            ReloadEvents.QuickMagReload += OnQuickMagReload;
            ReloadEvents.InternalMagReload += OnInternalMagReload;
            ReloadEvents.MalfFix += OnMalfFix;
        }

        public void Dispose()
        {
            ReloadEvents.WeaponStateReset -= OnWeaponStateReset;
            ReloadEvents.CheckAmmo -= OnCheckAmmo;
            ReloadEvents.ChamberCheck -= OnCheckChamber;
            ReloadEvents.Rechamber -= OnRechamber;
            ReloadEvents.MagReload -= OnMagReload;
            ReloadEvents.QuickMagReload -= OnQuickMagReload;
            ReloadEvents.InternalMagReload -= OnInternalMagReload;
            ReloadEvents.MalfFix -= OnMalfFix;
        }

        protected virtual void OnWeaponStateReset() { }

        protected virtual void OnMalfFix() { }

        protected virtual void OnRechamber() { }

        protected virtual void OnCheckChamber() { }

        protected virtual void OnCheckAmmo() { }

        protected virtual void OnInternalMagReload() { }

        protected virtual void OnMagReload() { }

        protected virtual void OnQuickMagReload() { }

        public virtual void OnEnter()
        {
            StanceEvents.RaiseOnStanceEntered(this);
        }

        public virtual void OnExit()
        {
            StanceEvents.RaiseOnStanceExited(this);
        }

        public virtual void OnHoldUpdate(float deltaTime) { } //TODO: implement

        public virtual void CorrectPositionCurveX() { }
    }
}
