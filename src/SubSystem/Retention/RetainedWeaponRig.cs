using EFT.Animations;
using HarmonyLib;
using RealismCommonLib.Utils;
using StanceOverhaul.SubSystem.Animator;
using UnityEngine;
using Pose = UnityEngine.Pose;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem.Retention
{
    /// <summary>
    /// Where the weapon is held, without any motion: the two values the springs work on.
    /// </summary>
    internal readonly struct HeldPlacement
    {
        public readonly Vector3 Hand; // left hand grip, view space
        public readonly Vector3 Turn; // away from pointing straight ahead, see PoseMath.ToTurn

        public HeldPlacement(Vector3 hand, Vector3 turn)
        {
            Hand = hand;
            Turn = turn;
        }

        public static HeldPlacement operator +(HeldPlacement a, HeldPlacement b) => new HeldPlacement(a.Hand + b.Hand, a.Turn + b.Turn);

        public static HeldPlacement operator -(HeldPlacement a, HeldPlacement b) => new HeldPlacement(a.Hand - b.Hand, a.Turn - b.Turn);

        public static HeldPlacement Lerp(HeldPlacement from, HeldPlacement to, float t)
        {
            return new HeldPlacement(Vector3.Lerp(from.Hand, to.Hand, t), Vector3.Lerp(from.Turn, to.Turn, t));
        }
    }

    /// <summary>
    /// Moves the retained weapon. One pair of springs carries it from place to place, tuned like the stance springs.
    /// The others give it its own breathing, bob, inertia and sway: clones of EFT's hands springs, fed with the same input
    /// every tick, so the motion is EFT's but keeps running on its own when the pistol takes over.
    /// </summary>
    internal class RetainedWeaponRig
    {
        private static readonly AccessTools.FieldRef<ProceduralWeaponAnimation, float> _displacementStrengthRef =
            AccessTools.FieldRefAccess<ProceduralWeaponAnimation, float>("_displacementStr");

        // turns the weapon bone's axes (barrel = -Y, up = +Z) so the weapon points straight ahead and upright in view space
        private static readonly Quaternion LevelRotation = Quaternion.LookRotation(Vector3.up, Vector3.back);

        // the heaviest weapon that can be retained swings back at this fraction of the normal speed
        private const float HeaviestReturnSpeed = 0.6f;

        private readonly InterpolatedSpring _hand;
        private readonly InterpolatedSpring _turn;
        private float _lastTickTime;

        private readonly InterpolatedSpring _position;
        private readonly InterpolatedSpring _rotation;
        private readonly BetterSpring _sway;
        private readonly BetterValProcessor[] _swayProcessors;
        private readonly Vector3 _swayFactors;
        private readonly float _displacementStrength;

        // the springs work in the space of the weapon root's parent, this takes them to view space
        private readonly Quaternion _springSpace;
        private readonly Vector3 _pivot;

        /// <summary>
        /// Create it while the weapon is still in hands, everything is seeded from its stats and current motion.
        /// </summary>
        /// <param name="weapon">Where the weapon is now, in view space.</param>
        /// <param name="pivot">Left hand grip, relative to the weapon bone. The weapon swings around the hand holding it.</param>
        /// <param name="weightFactor">0 = weightless, 1 = as heavy as retention allows.</param>
        public RetainedWeaponRig(ProceduralWeaponAnimation pwa, Quaternion viewRotation, Pose weapon, Vector3 pivot, float weightFactor)
        {
            PlayerSpring hands = pwa.HandsContainer;
            float returnSpeed = Mathf.Lerp(1f, HeaviestReturnSpeed, weightFactor);

            _position = CloneSpring(hands.HandsPosition, returnSpeed);
            _rotation = CloneSpring(hands.HandsRotation, returnSpeed);
            FollowLean(pwa);

            _sway = Cloner.ShallowClone(hands.SwaySpring);
            _sway._angularFrequency *= returnSpeed;
            _sway.Cache();

            _swayProcessors = BetterValProcessor.CreateInstance(pwa.MotionReact.MouseParameters);
            foreach (BetterValProcessor processor in _swayProcessors)
                processor.Initialize(_sway);

            _swayFactors = pwa.MotionReact.SwayFactors;
            _displacementStrength = _displacementStrengthRef(pwa);

            _springSpace = Quaternion.Inverse(viewRotation) * hands.WeaponRootAnim.parent.rotation;
            _pivot = pivot;

            HeldPlacement start = ToPlacement(weapon);
            _hand = CreateHoldSpring(start.Hand);
            _turn = CreateHoldSpring(start.Turn);
            _lastTickTime = Time.fixedTime;
        }

        private static InterpolatedSpring CreateHoldSpring(Vector3 start)
        {
            StatsSystem stats = StanceControllerInstance.StatsHandlerInstance;
            return new InterpolatedSpring(new Spring
            {
                Current = start,
                Zero = start,
                ReturnSpeed = stats.GetSpringReturnSpeed(),
                Damping = stats.GetSpringDamping()
            });
        }

        // Zero is where EFT puts its own fixed offsets, the retained pose replaces those so only the movement around it is kept
        private static InterpolatedSpring CloneSpring(Spring source, float returnSpeed)
        {
            Spring clone = Cloner.ShallowClone(source);
            clone.Current = source.Current - source.Zero;
            clone.Zero = Vector3.zero;
            clone.ReturnSpeed *= returnSpeed;
            return new InterpolatedSpring(clone);
        }

        // ================= Holding =================

        /// <summary>
        /// Where the springs are pulling the weapon.
        /// </summary>
        public HeldPlacement Goal
        {
            get => new HeldPlacement(_hand.Zero, _turn.Zero);
            set
            {
                _hand.Zero = value.Hand;
                _turn.Zero = value.Turn;
            }
        }

        public float DistanceToGoal => Vector3.Distance(_hand.Current, _hand.Zero);

        /// <summary>
        /// The goal is reached and something else holds the weapon now. The springs only swing out, see AddSwingOut.
        /// </summary>
        public void StartSwingOut()
        {
            _hand.Rebase();
            _turn.Rebase();
        }

        /// <summary>
        /// Call once per frame. Counts physics ticks itself, EFT stops its hands springs while there's no gun set up.
        /// </summary>
        public void TickHold()
        {
            int ticks = Mathf.RoundToInt((Time.fixedTime - _lastTickTime) / Time.fixedDeltaTime);
            _lastTickTime = Time.fixedTime;
            for (int i = 0; i < ticks; i++)
            {
                _hand.FixedUpdate(Time.fixedDeltaTime, 1);
                _turn.FixedUpdate(Time.fixedDeltaTime, 1);
            }
        }

        /// <summary>
        /// The placement that ends up at this weapon pose once the current motion is added.
        /// </summary>
        public HeldPlacement ToPlacement(Pose weapon)
        {
            Vector3 hand = weapon.position + weapon.rotation * _pivot - _springSpace * _position.Get();
            Quaternion rotation = Quaternion.Inverse(GetSwing()) * weapon.rotation;
            return new HeldPlacement(hand, PoseMath.ToTurn(rotation * Quaternion.Inverse(LevelRotation)));
        }

        /// <summary>
        /// Where the weapon is now, motion included. View space.
        /// </summary>
        public Pose GetWeaponPose()
        {
            return ToPose(new HeldPlacement(_hand.Current, _turn.Current));
        }

        /// <summary>
        /// Adds what's left of the springs' movement to a weapon that already has its own motion. View space.
        /// </summary>
        public Pose AddSwingOut(Pose weapon)
        {
            return ToPose(ToPlacement(weapon) + new HeldPlacement(_hand.Current, _turn.Current));
        }

        private Pose ToPose(HeldPlacement placement)
        {
            Vector3 hand = placement.Hand + _springSpace * _position.Get();
            Quaternion rotation = GetSwing() * PoseMath.FromTurn(placement.Turn) * LevelRotation;
            return new Pose(hand - rotation * _pivot, rotation);
        }

        // ================= Motion =================

        public void TickPosition(PlayerSpring hands, float dt, int nFixedFrames)
        {
            _position.CopyInputFrom(hands.HandsPosition);
            _position.FixedUpdate(dt, nFixedFrames);
        }

        public void TickRotation(ProceduralWeaponAnimation pwa, float dt, int nFixedFrames)
        {
            FollowLean(pwa);
            _rotation.CopyInputFrom(pwa.HandsContainer.HandsRotation);
            _rotation.FixedUpdate(dt, nFixedFrames);

            if ((pwa.Mask & EProceduralAnimationMask.MotionReaction) != 0)
            {
                foreach (BetterValProcessor processor in _swayProcessors)
                    processor.Process(pwa.MotionReact, dt, _swayFactors);
            }
            _sway.Process(dt);
        }

        private void FollowLean(ProceduralWeaponAnimation pwa)
        {
            _rotation.Zero = new Vector3(0f, pwa.RotationZeroSum.y, 0f);
        }

        // same sum and rotation order EFT uses for the weapon in hands
        private Quaternion GetSwing()
        {
            Vector3 sway = _sway.Value;
            Vector3 euler = _rotation.Get() + sway + _displacementStrength * new Vector3(sway.x, 0f, sway.z);
            Quaternion swing = Quaternion.Euler(euler.x, 0f, euler.z) * Quaternion.Euler(0f, euler.y, 0f);
            return _springSpace * swing * Quaternion.Inverse(_springSpace);
        }
    }
}
