using EFT;
using EFT.Animations;
using EFT.InputSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using RealismCommonLib.Events;
using RealismCommonLib.ModifierHandlers;
using RealismCommonLib.Utils;
using RootMotion.FinalIK;
using StanceOverhaul.Events;
using System;
using System.Collections.Generic;
using UnityEngine;
using Pose = UnityEngine.Pose;
using static RealismCommonLib.Plugin;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem.Retention
{
    /// <summary>
    /// Keeps the primary weapon in the left hand after a quick draw to the pistol.
    ///
    /// EFT can only have one item in hands, so the real weapon leaves the hands as usual and a model of it takes its place
    /// on the same frame, in the same spot. From then on the model is moved here and the left hand is held on its grip.
    /// Going back works the other way around: the model moves up to the real weapon, they trade places and the real one
    /// swings out from there.
    ///
    /// All poses are in view space: where EFT places the item in hands (ribcage position, look rotation).
    /// </summary>
    public class WeaponRetentionSystem : ISubSystem
    {
        private enum ERetentionState
        {
            None,
            Holding,     // moving to, or resting in, the left hand carry pose
            Raising,     // the player went back to the weapon
            Settling,    // the real weapon is back in both hands and still swinging from the move
            PuttingAway, // moving out of view
            LettingGo    // the model is gone, the left hand returns to the pistol
        }

        private static readonly AccessTools.FieldRef<Player, LimbIK[]> _limbsRef = AccessTools.FieldRefAccess<Player, LimbIK[]>("_limbs");

        // progress per second. Reloads and firing wait for a move to finish, so there's a limit to how slow it can get
        private const float SlowestMove = 0.5f;
        // share of the raise after which the left hand moves to where it holds the real weapon
        private const float LeftHandReturnStart = 0.5f;
        // long enough for loose springs to come to rest
        private const float SettleTime = 1.5f;
        // out of view this close to the put away position, in metres
        private const float PutAwayMargin = 0.08f;

        private const float LetGoTime = 0.2f;
        private const float LeftGripTime = 0.15f;
        private const float RightHandTime = 0.18f;
        private const float SprintPoseTime = 0.3f;

        // share of the configured transition speed
        private const float LowerSpeed = 0.8f;
        private const float RaiseSpeed = 0.6f;
        private const float PutAwaySpeed = 0.35f;

        // the pistol or the weapon being raised never showed up in the hands
        private const float SwapTimeout = 3f;
        // the first frames after skipping the draw animation still have a leftover pose
        private const int SettleFrames = 2;

        private static readonly Vector3 PutAwayPosition = new Vector3(-0.15f, -0.42f, -0.05f);
        private static readonly Vector3 PutAwayRotation = new Vector3(60f, -20f, 0f);
        // added to the sprint pose from the config
        private static readonly Vector3 SprintPositionOffset = new Vector3(-0.05f, 0.05f, 0f);
        private static readonly Vector3 SprintRotationOffset = new Vector3(0f, -10f, -15f);

        private ERetentionState _state = ERetentionState.None;
        private float _stateTime;
        private float _sprintWeight;

        private Weapon? _retained;
        private Weapon? _pistol;
        private RetainedWeaponModel? _model;
        private RetainedWeaponRig? _rig;

        // the current move from one place to the next
        private HeldPlacement _moveFrom;
        private float _moveProgress;
        private float _moveSpeed;       // progress per second

        // Same units as a stance's. The enter curves end on the carry pose: left hand from the left shoulder, weapon level at 0.
        // The exit curves only bend the path back or away, where that ends isn't fixed
        private Vector3Curve _enterPosition = null!;
        private Vector3Curve _enterRotation = null!;
        private Vector3Curve _exitPosition = null!;
        private Vector3Curve _exitRotation = null!;

        private Pose _weaponPose;       // where the model is now
        private Pose _leftHandFrom;     // relative to the weapon while it's held, view space while letting go
        private float _leftGripTime;
        private Pose _rightHandFrom;
        private float _rightHandTime;

        // last frame's poses for the gun in hands, so a swap can start from exactly what was on screen
        private Item? _capturedItem;
        private Pose _capturedWeapon;
        private Pose _capturedLeftHand;
        private Pose _capturedRightHand;

        private Player.FirearmController.SpawnOperation? _drawToSkip;
        private int _settleFrames;
        private readonly List<Renderer> _hidden = new List<Renderer>();
        private readonly List<Behaviour> _switchedOff = new List<Behaviour>();
        private readonly List<Renderer> _rendererBuffer = new List<Renderer>();

        private Action? _queuedAction;

        private FloatMultiplierHandle _recoil = null!;


        /// <summary>
        /// The weapon is in the left hand, including on its way in or out.
        /// </summary>
        public bool IsActive => _state == ERetentionState.Holding || _state == ERetentionState.Raising || _state == ERetentionState.PuttingAway;

        // the weapon in hands is hidden behind the model until they trade places
        public bool BlocksFiring => _state == ERetentionState.Raising;

        // on the way back to the weapon, until its rig has settled. The rig in hands plays the pistol's put-away and the
        // weapon's draw meanwhile, which the left arm has no part in
        public bool IsWaitingForWeapon => _state == ERetentionState.Raising && _settleFrames <= SettleFrames;

        public TacticalComboVisualController[]? RetainedTacticalDevices => _model?.TacticalDevices;

        // ================= Lifecycle =================

        public void RunOnAwake()
        {
            PlayerEvents.OnInventoryOpened += PutAway;
            StanceEvents.OnStanceReload += PutAway;
            WeaponStateInstance.OnWeaponStateChangedFc += AddOneHandedSway;
            _recoil = StatModifiers.RecoilStrength.Add(1f);
        }

        public void RunOnDestroy()
        {
            PlayerEvents.OnInventoryOpened -= PutAway;
            StanceEvents.OnStanceReload -= PutAway;
            WeaponStateInstance.OnWeaponStateChangedFc -= AddOneHandedSway;
            StatModifiers.RecoilStrength.Remove(_recoil);
            Clear();
        }

        public void RunOnUpdate(float deltaTime)
        {
            _recoil.Multiplier = IsActive
                ? StatsSystem.GetOneHandedPenalty(PluginConfig.RetentionRecoil.Value, SkillStateInstance.WeaponSkillLevel)
                : 1f;

            if (!IsActive)
            {
                RunQueuedAction();
                return;
            }

            Player player = PlayerStateInstance.Player;
            if (!player.HealthController.IsAlive || !_model!.IsAlive || !IsInPrimarySlot(player, _retained!))
            {
                Clear();
                return;
            }

            SkipDrawAnimation();

            Item? inHands = player.HandsController != null ? player.HandsController.Item : null;
            bool swappedToSomethingElse = inHands != null && inHands != _retained && inHands != _pistol;
            bool swapFailed = _stateTime > SwapTimeout &&
                ((_state == ERetentionState.Holding && inHands != _pistol) || (_state == ERetentionState.Raising && inHands != _retained));

            if (swappedToSomethingElse || swapFailed)
                StartPutAway();
            else if (!CanBodyRetain(player))
                PutAway();
        }

        // ================= Rules =================

        private bool CanRetain(Weapon weapon, Weapon pistol)
        {
            Player player = PlayerStateInstance.Player;

            return PluginConfig.EnableWeaponRetention.Value &&
                player.FirstPersonPointOfView &&
                _capturedItem == weapon &&
                IsInPrimarySlot(player, weapon) &&
                StanceControllerInstance.StatsHandlerInstance.EffectiveWeaponWeight <= PluginConfig.RetentionMaxWeight.Value &&
                (!pistol.HasChambers || pistol.ChamberAmmoCount > 0) && // racking the slide takes the left hand
                CanBodyRetain(player);
        }

        private static bool IsInPrimarySlot(Player player, Weapon weapon)
        {
            return player.Equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon).ContainedItem == weapon ||
                player.Equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon).ContainedItem == weapon;
        }

        private static bool CanBodyRetain(Player player)
        {
            if (player.IsInPronePose || PlayerStateInstance.IsMounting || PlayerStateInstance.IsUsingStationaryWeapon)
                return false;

            switch (player.MovementContext.CurrentState.Name)
            {
                case EPlayerState.ClimbOver:
                case EPlayerState.ClimbUp:
                case EPlayerState.VaultingFallDown:
                case EPlayerState.VaultingLanding:
                    return false;
                default:
                    return true;
            }
        }

        // ================= Weapon swaps =================

        /// <summary>
        /// A gun is about to be lowered to make room for the next item, which EFT doesn't always know yet (null).
        /// </summary>
        public void OnWeaponRemoveStarted(Player.FirearmController.Remove operation, Item? next)
        {
            if (operation.State == Player.EOperationState.Finished) return;

            Weapon weapon = operation.Weapon;
            _queuedAction = null; // it was meant for the gun that's leaving

            if (IsActive && weapon != _retained)
            {
                if (next == _retained)
                {
                    SetState(ERetentionState.Raising);
                    _settleFrames = 0;
                }
                else if (next != null)
                    StartPutAway();
                return;
            }

            bool retain = operation.Controller.CheckForFastWeaponSwitch(next) && CanRetain(weapon, (Weapon)next!);

            if (IsActive)
            {
                // swapped again before the weapon was back in the hands. The real one is still hidden, so the model carries on
                ShowWeaponInHands();
                StartRightHandBlend();
                if (retain)
                {
                    _pistol = (Weapon)next!;
                    SetState(ERetentionState.Holding);
                }
                else
                    StartPutAway();
            }
            else if (!retain || !StartRetaining(weapon, (Weapon)next!))
                return;

            // the model has taken over, the real weapon can go right away
            operation.FastForward();
        }

        /// <summary>
        /// A gun is about to be drawn.
        /// </summary>
        public void OnWeaponSpawnStarted(Player.FirearmController.SpawnOperation operation)
        {
            if (!IsActive || operation.Weapon != _retained) return;

            StartRightHandBlend();
            SetState(ERetentionState.Raising);

            // skipping it here would finish the swap while EFT is still in the middle of starting it
            _drawToSkip = operation;
            _settleFrames = 0;
            HideWeaponInHands(operation.Controller);
        }

        private bool StartRetaining(Weapon weapon, Weapon pistol)
        {
            Clear();

            Player player = PlayerStateInstance.Player;
            StatsSystem stats = StanceControllerInstance.StatsHandlerInstance;
            try
            {
                if (!LoadCurves())
                {
                    ModLogger.LogError("Weapon retention needs the retention curves in curves.json");
                    return false;
                }

                _model = RetainedWeaponModel.Create(player, weapon);
                if (_model == null) return false;

                float weightFactor = Mathf.Clamp01(stats.EffectiveWeaponWeight / PluginConfig.RetentionMaxWeight.Value);
                _rig = new RetainedWeaponRig(player.ProceduralWeaponAnimation, player.HandsRotation, _capturedWeapon, _model.LeftGrip.position, weightFactor);
            }
            catch (Exception ex)
            {
                // leave the swap to EFT
                ModLogger.LogError($"Weapon retention failed for {weapon.ShortName}: {ex}");
                Clear();
                return false;
            }

            _retained = weapon;
            _pistol = pistol;
            // the stats are still this weapon's, by the time it's raised or put away they're the pistol's
            _moveSpeed = stats.GetStanceSpeedModifier(PluginConfig.RetentionSpeed.Value * PluginConfig.GlobalStanceSpeed.Value);
            _weaponPose = _capturedWeapon;
            _leftHandFrom = PoseMath.RelativeTo(_capturedWeapon, _capturedLeftHand);
            _leftGripTime = 0f;
            _sprintWeight = PlayerStateInstance.IsSprinting ? 1f : 0f;
            StartRightHandBlend();

            _model.SetPose(GetView(player), _weaponPose);
            _model.GripWithFingers(player);
            SetState(ERetentionState.Holding);
            return true;
        }

        private bool LoadCurves()
        {
            _enterPosition = CurveDrawer.GetCurve("retention_enter_position")!;
            _enterRotation = CurveDrawer.GetCurve("retention_enter_rotation")!;
            _exitPosition = CurveDrawer.GetCurve("retention_exit_position")!;
            _exitRotation = CurveDrawer.GetCurve("retention_exit_rotation")!;
            // the pistol's four ship together, one is enough to spot an older curves.json
            return _enterPosition != null && _enterRotation != null && _exitPosition != null && _exitRotation != null
                && StanceControllerInstance.PistolRetention.EnterPositionCurve != null;
        }

        private void SkipDrawAnimation()
        {
            Player.FirearmController.SpawnOperation? operation = _drawToSkip;
            _drawToSkip = null;
            if (operation == null || operation.State == Player.EOperationState.Finished) return;

            // the draw animation does this when it chambers a round
            operation.OnAddAmmoInChamber();
            operation.FastForward();
        }

        // ================= Manipulations =================

        /// <summary>
        /// The player wants to do something that takes both hands. True = not now: it's done once the left hand is free.
        /// </summary>
        public bool TryPostpone(ECommand command) => TryPostpone(() => RunCommand(command));

        public bool TryPostpone(Action action)
        {
            if (!IsActive) return false;

            _queuedAction = action;
            PutAway();
            return true;
        }

        /// <summary>
        /// The pistol key was pressed again. True = that put the weapon away.
        /// </summary>
        public bool TryPutAway()
        {
            if (_state != ERetentionState.Holding) return false;

            PutAway();
            return true;
        }

        private void RunQueuedAction()
        {
            if (_queuedAction == null) return;

            Action action = _queuedAction;
            _queuedAction = null;
            if (PlayerStateInstance.WeaponIsReady && !PlayerStateInstance.IsInventoryOpen)
                action();
        }

        private static void RunCommand(ECommand command)
        {
            var translator = PlayerStateInstance.Player.GetComponent<PlayerOwner>()?.HandsInputTranslator as FirearmHandsInputTranslator;
            translator?.TranslateCommand(command);
        }

        // ================= State =================

        private void SetState(ERetentionState state)
        {
            if (_state == state) return;

            bool wasActive = IsActive;
            if (_rig != null)
            {
                // from the goal and not from the weapon, so a move that's cut short carries its speed into the next
                _moveFrom = _rig.Goal;
                _moveProgress = 0f;
            }

            _state = state;
            _stateTime = 0f;

            if (IsActive != wasActive)
                StanceEvents.RaiseOnWeaponRetentionChanged();
        }

        /// <summary>
        /// Frees the left hand. Ignored while the weapon is being raised, it's on its way back into both hands then.
        /// </summary>
        public void PutAway()
        {
            if (_state == ERetentionState.Holding)
                StartPutAway();
        }

        private void StartPutAway()
        {
            if (!IsActive || _state == ERetentionState.PuttingAway) return;

            _model!.PlaySound("Holster");
            SetState(ERetentionState.PuttingAway);
        }

        private void FinishPutAway(Player player)
        {
            _leftHandFrom = _capturedLeftHand;
            DestroyModel(player);
            SetState(ERetentionState.LettingGo);
        }

        private void FinishRaise(Player player)
        {
            ShowWeaponInHands();
            _model!.Destroy(player);
            _model = null;
            _pistol = null;
            _rig!.StartSwingOut();
            SetState(ERetentionState.Settling);
        }

        private void DestroyModel(Player? player)
        {
            _model?.Destroy(player);
            _model = null;
            _rig = null;
            _retained = null;
            _pistol = null;
        }

        private void Clear()
        {
            _drawToSkip = null;
            _queuedAction = null;
            ShowWeaponInHands();
            DestroyModel(PlayerStateInstance != null ? PlayerStateInstance.Player : null);
            SetState(ERetentionState.None);
        }

        // ================= Hiding the real weapon =================

        // called every frame while it's hidden, parts of the weapon can switch themselves on late
        private void HideWeaponInHands(Player.AbstractHandsController controller)
        {
            controller.ControllerGameObject.GetComponentsInChildren(true, _rendererBuffer);
            foreach (Renderer renderer in _rendererBuffer)
            {
                if (renderer.forceRenderingOff) continue;
                renderer.forceRenderingOff = true;
                _hidden.Add(renderer);
            }
            _rendererBuffer.Clear();

            // lasers and lights would still show, on top of the model's own
            foreach (TacticalComboVisualController device in controller.ControllerGameObject.GetComponentsInChildren<TacticalComboVisualController>(true))
            {
                foreach (Behaviour part in device.GetComponentsInChildren<Behaviour>(true))
                {
                    if (!part.enabled || !(part is LaserBeam || part is Light)) continue;
                    part.enabled = false;
                    _switchedOff.Add(part);
                }
            }
        }

        private void ShowWeaponInHands()
        {
            foreach (Renderer renderer in _hidden)
            {
                if (renderer != null)
                    renderer.forceRenderingOff = false;
            }
            _hidden.Clear();

            foreach (Behaviour part in _switchedOff)
            {
                if (part != null)
                    part.enabled = true;
            }
            _switchedOff.Clear();
        }

        // ================= One-handed aiming =================

        // runs after EFT has worked out its own sway for a change of aim, pose or weapon
        private void AddOneHandedSway(Player.FirearmController controller)
        {
            ProceduralWeaponAnimation pwa = PlayerStateInstance.PWA;
            if (!IsActive || !pwa.IsAiming || controller.Item != _pistol) return;

            float sway = StatsSystem.GetOneHandedPenalty(PluginConfig.RetentionAimSway.Value, SkillStateInstance.StrengthLevel);
            // EFT doesn't redo both values every time this runs, so start from its own or they'd add up
            pwa.UpdateSwayFactors();
            pwa.MotionReact.SwayFactors *= sway;
            pwa.Breath.Intensity = pwa.IntensityByPoseLevel * pwa.IntensityByAiming * sway;
        }

        // ================= Motion =================

        public void TickPosition(PlayerSpring hands, float dt, int nFixedFrames)
        {
            _rig?.TickPosition(hands, dt, nFixedFrames);
        }

        public void TickRotation(ProceduralWeaponAnimation pwa, float dt, int nFixedFrames)
        {
            _rig?.TickRotation(pwa, dt, nFixedFrames);
        }

        /// <summary>
        /// Runs when the weapon in hands is where it's going to be this frame and before the hands are put on it.
        /// </summary>
        public void OnWeaponPlaced(Player player)
        {
            // swapping here and not at the end of the last move, so the real weapon's first frame already has the swing
            if (_state == ERetentionState.Raising && _moveProgress >= 1f)
                FinishRaise(player);

            if (_state == ERetentionState.Settling)
                Settle(player);
        }

        private void Settle(Player player)
        {
            if (_stateTime >= SettleTime || !(player.HandsController is Player.FirearmController controller) || controller.Item != _retained)
            {
                DestroyModel(player);
                SetState(ERetentionState.None);
                return;
            }

            _rig!.TickHold();

            Pose view = GetView(player);
            PlayerSpring hands = player.ProceduralWeaponAnimation.HandsContainer;
            Pose weapon = PoseMath.Combine(view, _rig.AddSwingOut(GetRealWeaponPose(player, view)));
            // EFT places the root again every frame, so this doesn't add up
            Pose root = PoseMath.Combine(weapon, PoseMath.RelativeTo(PoseMath.Of(hands.Weapon), PoseMath.Of(hands.WeaponRootAnim)));
            hands.WeaponRootAnim.SetPositionAndRotation(root.position, root.rotation);
        }

        /// <summary>
        /// Runs after EFT has set the hand IK targets for the frame and before the arms are solved.
        /// </summary>
        public void OnIkTargetsSet(Player player, float dt)
        {
            Pose view = GetView(player);

            if (_state != ERetentionState.None)
            {
                _stateTime += dt;
                if (_state == ERetentionState.LettingGo)
                    LetGo(player, view);
                else if (IsActive && _model!.IsAlive)
                    UpdateRetained(player, view, dt);
            }

            Capture(player, view);
        }

        private static Pose GetView(Player player)
        {
            return new Pose(player.PlayerBones.Ribcage.Original.position, player.HandsRotation);
        }

        private void UpdateRetained(Player player, Pose view, float dt)
        {
            bool weaponIsBack = _state == ERetentionState.Raising && IsRealWeaponReady(player);
            Pose realWeapon = weaponIsBack ? GetRealWeaponPose(player, view) : _weaponPose;

            _sprintWeight = Mathf.MoveTowards(_sprintWeight, PlayerStateInstance.IsSprinting ? 1f : 0f, dt / SprintPoseTime);
            switch (_state)
            {
                case ERetentionState.Holding:
                    MoveTowards(GetCarryPlacement(player, view), _enterPosition, _enterRotation, LowerSpeed, dt);
                    break;
                case ERetentionState.PuttingAway:
                    MoveTowards(GetPlacement(player, view, PutAwayPosition, PutAwayRotation), _exitPosition, _exitRotation, PutAwaySpeed, dt);
                    break;
                case ERetentionState.Raising when weaponIsBack:
                    MoveTowards(_rig!.ToPlacement(realWeapon), _exitPosition, _exitRotation, RaiseSpeed, dt);
                    break;
            }
            _rig!.TickHold();
            _weaponPose = _rig.GetWeaponPose();
            _model!.SetPose(view, _weaponPose);

            LimbIK left = _limbsRef(player)[0];
            LimbIK right = _limbsRef(player)[1];
            Pose animatedLeft = GetIkTarget(left, view);
            Pose animatedRight = GetIkTarget(right, view);

            _leftGripTime += dt;
            Pose grip = PoseMath.Lerp(_leftHandFrom, _model.LeftGrip, Smooth(_leftGripTime / LeftGripTime));
            Pose leftHand = PoseMath.Combine(_weaponPose, grip);

            float leftHandReturn = 0f;
            if (weaponIsBack)
            {
                // EFT has the hands on the hidden weapon, put them in the same spot on the model
                leftHandReturn = Smooth((_moveProgress - LeftHandReturnStart) / (1f - LeftHandReturnStart));
                leftHand = PoseMath.Lerp(leftHand, MoveToModel(animatedLeft, realWeapon), leftHandReturn);
                animatedRight = MoveToModel(animatedRight, realWeapon);
            }

            float leftWeight = Mathf.Lerp(1f, left.solver.IKPositionWeight, leftHandReturn);
            SetIkTarget(left, view, leftHand, leftWeight);
            player.HandPosers[0].weight = leftWeight;
            _model.GripWithFingers(player);

            // until the next gun is there, the right hand stays where it let go of the last one
            if (weaponIsBack || (player.HandsController != null && player.HandsController.Item != _retained))
                _rightHandTime += dt;
            float rightBlend = Smooth(_rightHandTime / RightHandTime);
            if (rightBlend < 1f)
                SetIkTarget(right, view, PoseMath.Lerp(_rightHandFrom, animatedRight, rightBlend), Mathf.Lerp(1f, right.solver.IKPositionWeight, rightBlend));
            else if (weaponIsBack)
                SetIkTarget(right, view, animatedRight, right.solver.IKPositionWeight);

            if (_state == ERetentionState.PuttingAway && _moveProgress >= 1f && _rig.DistanceToGoal < PutAwayMargin)
            {
                Capture(player, view);
                FinishPutAway(player);
            }
        }

        private Pose MoveToModel(Pose hand, Pose realWeapon)
        {
            return PoseMath.Combine(_weaponPose, PoseMath.RelativeTo(realWeapon, hand));
        }

        private bool IsRealWeaponReady(Player player)
        {
            if (!(player.HandsController is Player.FirearmController controller) || controller.Item != _retained) return false;

            HideWeaponInHands(controller);
            if (_drawToSkip != null || controller.CurrentOperation is Player.FirearmController.SpawnOperation) return false;

            return ++_settleFrames > SettleFrames;
        }

        private static Pose GetRealWeaponPose(Player player, Pose view)
        {
            return PoseMath.RelativeTo(view, PoseMath.Of(player.ProceduralWeaponAnimation.HandsContainer.Weapon));
        }

        // The curves pull the springs along and the springs add the weight, same as a stance transition.
        // A move can start anywhere (aiming, in a stance, halfway through another move), so whatever the ends of the curve
        // are off by is blended in: it always starts from the last goal and ends on the target.
        private void MoveTowards(HeldPlacement target, Vector3Curve position, Vector3Curve rotation, float speedModifier, float dt)
        {
            _moveProgress = Mathf.Clamp01(_moveProgress + Mathf.Max(SlowestMove, _moveSpeed * speedModifier) * dt);

            // quick off the mark, then slowing down
            float blend = _moveProgress * (2f - _moveProgress);
            _rig!.Goal = Evaluate(position, rotation, _moveProgress) + HeldPlacement.Lerp(
                _moveFrom - Evaluate(position, rotation, 0f),
                target - Evaluate(position, rotation, 1f),
                blend);
        }

        private static HeldPlacement Evaluate(Vector3Curve position, Vector3Curve rotation, float progress)
        {
            return new HeldPlacement(position.Evaluate(progress), PoseMath.ToTurn(Quaternion.Euler(rotation.Evaluate(progress))));
        }

        private HeldPlacement GetCarryPlacement(Player player, Pose view)
        {
            return HeldPlacement.Lerp(
                GetPlacement(player, view, _enterPosition.Evaluate(1f), _enterRotation.Evaluate(1f)),
                GetPlacement(player, view, PluginConfig.RetentionSprintPosition.Value + SprintPositionOffset, PluginConfig.RetentionSprintRotation.Value + SprintRotationOffset),
                Smooth(_sprintWeight));
        }

        // Placed by the left hand and from the shoulder, so every weapon ends up within reach whatever its length and grip,
        // and the arm's own movement (sprinting, leaning) carries over
        private static HeldPlacement GetPlacement(Player player, Pose view, Vector3 handFromShoulder, Vector3 euler)
        {
            Vector3 shoulder = PoseMath.RelativeTo(view, PoseMath.Of(_limbsRef(player)[0].solver.bone1.transform)).position;
            return new HeldPlacement(shoulder + handFromShoulder, PoseMath.ToTurn(Quaternion.Euler(euler)));
        }

        private void LetGo(Player player, Pose view)
        {
            float t = Smooth(_stateTime / LetGoTime);
            LimbIK left = _limbsRef(player)[0];

            SetIkTarget(left, view, PoseMath.Lerp(_leftHandFrom, GetIkTarget(left, view), t), Mathf.Lerp(1f, left.solver.IKPositionWeight, t));

            if (t >= 1f)
                SetState(ERetentionState.None);
        }

        private void StartRightHandBlend()
        {
            _rightHandFrom = _capturedRightHand;
            _rightHandTime = 0f;
        }

        private void Capture(Player player, Pose view)
        {
            _capturedLeftHand = GetHandPose(_limbsRef(player)[0], view);
            _capturedRightHand = GetHandPose(_limbsRef(player)[1], view);

            Transform? weapon = player.ProceduralWeaponAnimation.HandsContainer.Weapon;
            _capturedItem = weapon != null && player.HandsController is Player.FirearmController controller ? controller.Item : null;
            if (_capturedItem != null)
                _capturedWeapon = GetRealWeaponPose(player, view);
        }

        // ================= Arm IK =================

        // where the hand really ends up: the body animation takes over from the IK target as its weight drops (e.g. sprinting)
        private static Pose GetHandPose(LimbIK limb, Pose view)
        {
            Pose animated = PoseMath.RelativeTo(view, PoseMath.Of(limb.solver.bone3.transform));
            return PoseMath.Lerp(animated, GetIkTarget(limb, view), limb.solver.IKPositionWeight);
        }

        private static Pose GetIkTarget(LimbIK limb, Pose view)
        {
            return PoseMath.RelativeTo(view, new Pose(limb.solver.IKPosition, limb.solver.IKRotation));
        }

        private static void SetIkTarget(LimbIK limb, Pose view, Pose hand, float weight)
        {
            Pose world = PoseMath.Combine(view, hand);
            limb.solver.SetIKPosition(world.position);
            limb.solver.SetIKRotation(world.rotation);
            limb.solver.IKPositionWeight = weight;
            limb.solver.IKRotationWeight = weight;
        }

        // ================= Rendering =================

        /// <summary>
        /// Runs when EFT has squashed the arms and the weapon in hands for the frame.
        /// </summary>
        public void OnFovSquashApplied(Player player)
        {
            if (IsActive && _model!.IsAlive)
                _model.ApplyFovSquash(player.PlayerBones.Ribcage.Original.localScale.z);
        }

        private static float Smooth(float t)
        {
            return Mathf.SmoothStep(0f, 1f, t);
        }
    }
}
