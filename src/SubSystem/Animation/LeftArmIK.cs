using EFT;
using HarmonyLib;
using RootMotion.FinalIK;
using StanceOverhaul.SubSystem.Aiming;
using StanceOverhaul.SubSystem.Retention;
using UnityEngine;
using Pose = UnityEngine.Pose;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem.Animator
{
    /// <summary>
    /// The local player's left arm, run between vanilla's AdjustElbows and the arm solve (IkApply).
    /// Picks which way the elbow bends, and measures the arm's reach for WeaponOffsetAnimator's reach pull.
    /// </summary>
    internal class LeftArmIK
    {
        // A goal crossing the arm line flips the elbow to the other side in one frame. The swing limit turns that into a sweep around the arm.
        private const float MaxElbowSwingSpeed = 540f; // deg/s
        // a direction across the arm shorter than this (squared) is treated as having no direction
        private const float MinBendSqr = 1e-6f;
        private const float MinArmLength = 0.01f; // metres
        // The elbow snaps straight over the last few cm before full reach. Past (full length - this), the hand target is eased
        // in so the arm straightens gradually. The hand stops at most ~0.37 x this short of the grip at full reach.
        private const float SoftReach = 0.025f; // metres

        private static readonly AccessTools.FieldRef<Player, LimbIK[]> _limbsRef = AccessTools.FieldRefAccess<Player, LimbIK[]>("_limbs");

        private readonly WeaponOffsetAnimator _weaponOffsetAnimator;

        private Vector3 _lastBendDirLocal; // torso space, so turning doesn't count as swinging
        private int _lastBendFrame = -10;

        // On a weapon swap EFT takes the upper arm from the new weapon's rig in one frame, and the body animation behind the
        // forearm changes too. Both are eased over from where they were, or the elbow pops and the wrist twists.
        // Rotation counts as much as position: the solver only points the arm at the hand and keeps the roll it had.
        private const float SwapBlendTime = 0.3f;
        private const float SwapElbowSwingSpeed = 180f; // deg/s, right after a swap

        private Transform? _shoulderRig;
        private float _swapTime = SwapBlendTime;
        private int _lastShoulderFrame = -10;
        private Pose _shoulder; // view space
        private Pose _shoulderFrom;
        private Quaternion _forearm; // before the solve, relative to the upper arm
        private Quaternion _forearmFrom;

        private float SwapBlend => Mathf.SmoothStep(0f, 1f, _swapTime / SwapBlendTime);

        public LeftArmIK(WeaponOffsetAnimator weaponOffsetAnimator)
        {
            _weaponOffsetAnimator = weaponOffsetAnimator;
        }

        /// <summary>
        /// Runs after EFT has placed the shoulders and before anything reads them.
        /// </summary>
        public void SmoothWeaponSwap(Player? player, float dt)
        {
            if (player == null) return;

            MovementContext movement = player.MovementContext;
            PlayerBones bones = player.PlayerBones;
            Transform rig = bones.Shoulders_Anim[0];
            if (rig == null || movement.IsInMountedState || movement.StationaryWeapon != null)
                return;

            Transform shoulder = bones.Shoulders[0];
            Transform forearm = _limbsRef(player)[0].solver.bone2.transform;
            Pose view = new Pose(bones.Ribcage.Original.position, player.HandsRotation);

            bool hasRecentPose = _lastShoulderFrame >= Time.frameCount - 1;
            if (!hasRecentPose)
            {
                _swapTime = SwapBlendTime;
            }
            else if (rig != _shoulderRig || StanceControllerInstance.RetentionInstance.IsWaitingForWeapon)
            {
                // restarting every frame while waiting keeps the arm where it is
                _swapTime = 0f;
                _shoulderFrom = _shoulder;
                _forearmFrom = _forearm;
            }

            _shoulder = PoseMath.RelativeTo(view, PoseMath.Of(shoulder));
            _forearm = forearm.localRotation;

            if (_swapTime < SwapBlendTime)
            {
                _shoulder = PoseMath.Lerp(_shoulderFrom, _shoulder, SwapBlend);
                _forearm = Quaternion.Slerp(_forearmFrom, _forearm, SwapBlend);
                Pose world = PoseMath.Combine(view, _shoulder);
                shoulder.SetPositionAndRotation(world.position, world.rotation);
                forearm.localRotation = _forearm;
                _swapTime += dt;
            }

            _shoulderRig = rig;
            _lastShoulderFrame = Time.frameCount;
        }

        public void Apply(Player player, float curveWeight)
        {
            MovementContext movement = player.MovementContext;
            if (movement.IsInMountedState || movement.StationaryWeapon != null)
                return;

            IKSolverLimb solver = _limbsRef(player)[0].solver;
            Vector3 shoulderPos = solver.bone1.transform.position;
            Vector3 handPos = solver.IKPosition;

            Vector3 arm = handPos - shoulderPos;
            if (arm.sqrMagnitude < 0.0001f) return;
            float distance = arm.magnitude;
            arm /= distance;

            float armLength = GetArmLength(solver);
            bool hasArmLength = armLength >= MinArmLength;

            // reported before softening, the gun's pull needs the real reach
            if (hasArmLength) ReportReach(player, solver, shoulderPos, handPos, distance, armLength);
            SetBendGoal(player, solver, curveWeight, shoulderPos, handPos, arm);
            if (hasArmLength) SoftenReach(solver, shoulderPos, arm, distance, armLength);
        }

        private static float GetArmLength(IKSolverLimb solver)
        {
            return Vector3.Distance(solver.bone1.transform.position, solver.bone2.transform.position)
                + Vector3.Distance(solver.bone2.transform.position, solver.bone3.transform.position);
        }

        // eases the hand target in over the last SoftReach before full length, so the solver never reaches its snap
        private static void SoftenReach(IKSolverLimb solver, Vector3 shoulderPos, Vector3 arm, float distance, float armLength)
        {
            float softStart = armLength - SoftReach;
            if (distance <= softStart) return;

            float softened = softStart + SoftReach * (1f - Mathf.Exp(-(distance - softStart) / SoftReach));
            solver.SetIKPosition(shoulderPos + arm * softened);
        }

        // Only the bend goal's direction across the arm matters to the solver, so everything here is a direction around the arm.
        private void SetBendGoal(Player player, IKSolverLimb solver, float curveWeight, Vector3 shoulderPos, Vector3 handPos, Vector3 arm)
        {
            Transform torso = player.ProceduralWeaponAnimation.HandsContainer.TrackingTransform;
            Vector3 stanceBend = Vector3.ProjectOnPlane(GetStanceElbowDirection(torso), arm);

            float elbowCurve = Mathf.Clamp01(curveWeight * player.GetCurveValue(PlayerAnimator.ELBOW_LEFT_WEIGHT));
            float vanillaWeight = GetVanillaWeight(player, elbowCurve);
            bool hasRecentBend = _lastBendFrame >= Time.frameCount - 1;

            // vanilla's direction is only needed to blend toward, to stand in for an undefined stance one, or to restart the swing limit from
            Vector3 vanillaBend = vanillaWeight > 0f || IsUndefined(stanceBend) || !hasRecentBend
                ? Vector3.ProjectOnPlane(GetVanillaGoal(solver, handPos, elbowCurve) - shoulderPos, arm)
                : Vector3.zero;

            Vector3 bendDir = BlendAroundArm(stanceBend, vanillaBend, arm, vanillaWeight);
            bendDir = LimitSwing(bendDir, vanillaBend, arm, torso, hasRecentBend);

            if (IsUndefined(bendDir))
                return; // vanilla goal stays, same as the solver keeping its last bend

            solver.bendGoal.position = shoulderPos + bendDir;
        }

        // Down and out to the left, with a small -forward term. TrackingTransform stands in for a chest bone.
        private static Vector3 GetStanceElbowDirection(Transform torso)
        {
            return (torso.up * -0.6f + (-torso.right) * 0.5f + torso.forward * -0.25f).normalized;
        }

        // How much vanilla's elbow goal is used instead of the stance one: during blind fire (a body animation), when the
        // Elbow_Left curve says the body animation owns the elbow, and during reloads and manipulations, when the clip's
        // elbow marker on the weapon rig is used, with the stance rotation taken off it (GetVanillaGoal)
        private float GetVanillaWeight(Player player, float elbowCurve)
        {
            float blindFire = Mathf.Abs(player.ProceduralWeaponAnimation.BlindfireBlender.Value);
            return Mathf.Max(Mathf.Max(blindFire, elbowCurve), _weaponOffsetAnimator.ElbowHandoffWeight);
        }

        // The clip's elbow marker is on the weapon rig, so the stance rotation swings it round with the gun.
        // Undo that around the hand, so it sits where the clip put it relative to the body.
        // A goal from the body animation (Elbow_Left curve) isn't on the rig, so it's left as is.
        private static Vector3 GetVanillaGoal(IKSolverLimb solver, Vector3 handPos, float elbowCurve)
        {
            Vector3 goal = solver.bendGoal.position;
            if (elbowCurve >= 1f || !StanceFreePoseCapture.TryGetStanceRotationDelta(out Quaternion stanceUndo))
                return goal;

            Quaternion undo = Quaternion.Slerp(Quaternion.identity, stanceUndo, 1f - elbowCurve);
            return handPos + undo * (goal - handPos);
        }

        // Blending by angle around the arm keeps the handoff even, a position lerp would favour whichever goal is further from the shoulder
        private static Vector3 BlendAroundArm(Vector3 stanceBend, Vector3 vanillaBend, Vector3 arm, float vanillaWeight)
        {
            if (IsUndefined(vanillaBend)) return stanceBend.normalized;
            if (IsUndefined(stanceBend)) return vanillaBend.normalized;

            return SwingAroundArm(stanceBend.normalized, arm, Vector3.SignedAngle(stanceBend, vanillaBend, arm) * vanillaWeight);
        }

        private Vector3 LimitSwing(Vector3 desired, Vector3 fallback, Vector3 arm, Transform torso, bool hasRecentBend)
        {
            // after a gap (mounting etc.) start from where vanilla had the elbow
            Vector3 previous = hasRecentBend
                ? Vector3.ProjectOnPlane(torso.TransformDirection(_lastBendDirLocal), arm)
                : fallback;

            Vector3 result;
            if (IsUndefined(previous))
            {
                result = desired;
            }
            else if (IsUndefined(desired))
            {
                result = previous.normalized;
            }
            else
            {
                previous.Normalize();
                float maxStep = Mathf.Lerp(SwapElbowSwingSpeed, MaxElbowSwingSpeed, SwapBlend) * Time.deltaTime;
                result = SwingAroundArm(previous, arm, Mathf.Clamp(Vector3.SignedAngle(previous, desired, arm), -maxStep, maxStep));
            }

            if (!IsUndefined(result))
            {
                _lastBendDirLocal = torso.InverseTransformDirection(result);
                _lastBendFrame = Time.frameCount;
            }
            return result;
        }

        // How much of the arm's full length the hand target needs. Feeds the gun's reach pull in WeaponOffsetAnimator
        private void ReportReach(Player player, IKSolverLimb solver, Vector3 shoulderPos, Vector3 handPos, float distance, float armLength)
        {
            // hand is on a door, compass etc., moving the gun won't bring it closer
            if (player.LeftHandInteractionTarget != null && player.ThirdIkWeight.Value > 0f) return;
            // or it's on a retained weapon, which isn't attached to the gun
            if (StanceControllerInstance.RetentionInstance.IsActive) return;
            if (solver.IKPositionWeight <= 0f) return;

            Transform root = player.ProceduralWeaponAnimation.HandsContainer.WeaponRootAnim;
            if (root == null) return;
            Transform parent = root.parent;
            if (parent == null) return;

            Vector3 toShoulder = shoulderPos - handPos;

            // back along the view, and left across it on the horizontal, each capped separately by the pull. No up/down.
            // Zero left axis when looking straight up or down, which leaves only the back pull
            Vector3 back = -player.LookDirection;
            Vector3 left = Vector3.Cross(player.LookDirection, Vector3.up).normalized;
            float leftShare = Vector3.Dot(toShoulder / distance, left);

            _weaponOffsetAnimator.ReportLeftArmReach(distance / armLength, armLength,
                parent.InverseTransformVector(back), parent.InverseTransformVector(left), leftShare);
        }

        private static Vector3 SwingAroundArm(Vector3 direction, Vector3 arm, float degrees)
        {
            return Quaternion.AngleAxis(degrees, arm) * direction;
        }

        private static bool IsUndefined(Vector3 direction)
        {
            return direction.sqrMagnitude < MinBendSqr;
        }
    }
}
