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
    /// EFT can only have one item in hands, so the real weapon is swapped for a model of it, which this class moves around.
    /// Going back, the model moves up to the real weapon and they swap again.
    ///
    /// All poses are in view space (ribcage position, look rotation).
    /// </summary>
    public class WeaponRetentionSystem : ISubSystem
    {
        private enum ERetentionState
        {
            None,
            Holding,     // includes the move down to the carry pose
            Raising,
            Settling,    // real weapon is back, still swinging from the move
            PuttingAway,
            LettingGo    // model is gone, left hand returns to the pistol
        }

        private static readonly AccessTools.FieldRef<Player, LimbIK[]> _limbsRef = AccessTools.FieldRefAccess<Player, LimbIK[]>("_limbs");

        // progress per second, reloads and firing have to wait for a move to finish
        private const float SlowestMove = 0.5f;
        // raise progress where the left hand starts moving to its normal grip
        private const float LeftHandReturnStart = 0.5f;
        private const float SettleTime = 1.5f;
        private const float PutAwayMargin = 0.08f; // metres, close enough to be out of view

        private const float LetGoTime = 0.2f;
        // a bit before the hand arrives, the springs need a moment to react
        private const float HandReturnKickTime = 0.12f;
        private const float LeftGripTime = 0.15f;
        private const float RightHandTime = 0.18f;
        private const float SprintPoseTime = 0.3f;

        // multipliers on the Transition Speed setting
        private const float LowerSpeed = 0.8f;
        private const float RaiseSpeed = 0.6f;
        private const float PutAwaySpeed = 0.35f;

        // give up if the next gun never shows up in hands
        private const float SwapTimeout = 3f;
        // the pose is still wrong for the first frames after skipping the draw
        private const int SettleFrames = 2;

        private static readonly Vector3 PutAwayPosition = new Vector3(-0.15f, -0.42f, -0.05f);
        private static readonly Vector3 PutAwayRotation = new Vector3(60f, -20f, 0f);
        // added to the sprint pose from the config
        private static readonly Vector3 SprintPositionOffset = new Vector3(-0.05f, 0.05f, 0f);
        private static readonly Vector3 SprintRotationOffset = new Vector3(0f, -10f, -15f);
        // muzzle up, tilt right, muzzle right / right, back, up
        private static readonly Vector3 HandReturnRotationKick = new Vector3(-0.35f, 0.2f, 0.1f);
        private static readonly Vector3 HandReturnPositionKick = new Vector3(0.0005f, 0.0005f, 0.001f);

        private ERetentionState _state = ERetentionState.None;
        private float _stateTime;
        private float _sprintWeight;

        private Weapon? _retained;
        private Weapon? _pistol;
        private RetainedWeaponModel? _model;
        private RetainedWeaponRig? _rig;

        private HeldPlacement _moveFrom;
        private float _moveProgress;
        private float _moveSpeed; // progress per second

        // The enter curves end on the carry pose, measured from the left shoulder.
        // The exit curves only bend the path, so they start and end at 0
        private Vector3Curve _enterPosition = null!;
        private Vector3Curve _enterRotation = null!;
        private Vector3Curve _exitPosition = null!;
        private Vector3Curve _exitRotation = null!;

        private Pose _weaponPose;
        private Pose _leftHandFrom; // relative to the weapon while it's held, view space while letting go
        private float _leftGripTime;
        private Pose _rightHandFrom;
        private float _rightHandTime;

        // last frame's poses, so a swap starts from what was on screen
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

        // the weapon in hands is still hidden
        public bool BlocksFiring => _state == ERetentionState.Raising;

        // the rig in hands is still playing the pistol's put-away or the weapon's draw, the left arm should ignore both
        public bool IsWaitingForWeapon => _state == ERetentionState.Raising && _settleFrames <= SettleFrames;

        public TacticalComboVisualController[]? RetainedTacticalDevices => _model?.TacticalDevices;

        // stats only exist for the gun in hands, so these are saved while each one is
        public float RetainedWeightFactor { get; private set; } = 1f;
        public float PistolWeightFactor { get; private set; } = 1f;

        // ================= Lifecycle =================

        public void RunOnAwake()
        {
            PlayerEvents.OnInventoryOpened += PutAway;
            StanceEvents.OnStanceReload += PutAway;
            WeaponStateInstance.OnWeaponStateChangedFc += OnWeaponStateChanged;
            _recoil = StatModifiers.RecoilStrength.Add(1f);
        }

        public void RunOnDestroy()
        {
            PlayerEvents.OnInventoryOpened -= PutAway;
            StanceEvents.OnStanceReload -= PutAway;
            WeaponStateInstance.OnWeaponStateChangedFc -= OnWeaponStateChanged;
            StatModifiers.RecoilStrength.Remove(_recoil);
            Clear();
        }

        public void RunOnUpdate(float deltaTime)
        {
            _recoil.Multiplier = IsActive
                ? StatsSystem.GetOneHandedPenalty(PluginConfig.RetentionRecoil.Value, StatsSystem.HandgunSkillLevel)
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
                !ChambersOnDraw(pistol) &&
                CanBodyRetain(player);
        }

        // racking the slide takes the left hand
        private static bool ChambersOnDraw(Weapon pistol)
        {
            return pistol.HasChambers && pistol.ChamberAmmoCount == 0 && pistol.GetCurrentMagazineCount() > 0;
        }

        private static bool IsInPrimarySlot(Player player, Weapon weapon)
        {
            return player.Equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon).ContainedItem == weapon ||
                player.Equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon).ContainedItem == weapon;
        }

        private static bool CanBodyRetain(Player player)
        {
            if (player.IsInPronePose || PlayerStateInstance.IsMounting || PlayerStateInstance.IsUsingStationaryWeapon ||
                HealthStateInstance.HasInjuredArm)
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
        /// A gun is about to be put away. next is null when EFT doesn't know it yet.
        /// </summary>
        public void OnWeaponRemoveStarted(Player.FirearmController.Remove operation, Item? next)
        {
            if (operation.State == Player.EOperationState.Finished) return;

            Weapon weapon = operation.Weapon;
            _queuedAction = null; // meant for the gun that's leaving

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
                // swapped again mid-raise, the model just carries on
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

            // the model is showing now, no need for the put-away animation
            operation.FastForward();
        }

        public void OnWeaponSpawnStarted(Player.FirearmController.SpawnOperation operation)
        {
            if (!IsActive || operation.Weapon != _retained) return;

            StartRightHandBlend();
            SetState(ERetentionState.Raising);

            // EFT is still starting the draw, so skip it on the next update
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
            // has to be read now, the stats switch to the pistol's
            _moveSpeed = stats.GetStanceSpeedModifier(PluginConfig.RetentionSpeed.Value * PluginConfig.GlobalStanceSpeed.Value);
            RetainedWeightFactor = stats.RetainedWeightFactor;
            PistolWeightFactor = 1f; // not known until it's drawn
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
            // checking one pistol curve is enough to spot an old curves.json
            return _enterPosition != null && _enterRotation != null && _exitPosition != null && _exitRotation != null
                && StanceControllerInstance.PistolRetention.EnterPositionCurve != null;
        }

        private void SkipDrawAnimation()
        {
            Player.FirearmController.SpawnOperation? operation = _drawToSkip;
            _drawToSkip = null;
            if (operation == null || operation.State == Player.EOperationState.Finished) return;

            // normally an event in the draw animation, when it chambers a round
            operation.OnAddAmmoInChamber();
            operation.FastForward();
        }

        // ================= Manipulations =================

        /// <summary>
        /// Puts the weapon away first and runs the action after. False if there's nothing to put away.
        /// </summary>
        public bool TryPostpone(ECommand command) => TryPostpone(() => RunCommand(command));

        public bool TryPostpone(Action action)
        {
            if (!IsActive) return false;

            _queuedAction = action;
            PutAway();
            return true;
        }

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
                // from the goal, not the weapon's position, so an interrupted move keeps its speed
                _moveFrom = _rig.Goal;
                _moveProgress = 0f;
            }

            _state = state;
            _stateTime = 0f;

            if (IsActive != wasActive)
                StanceEvents.RaiseOnWeaponRetentionChanged();
        }

        /// <summary>
        /// Does nothing during a raise, the left hand is needed for the weapon then.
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

        // called every frame, some parts only show up later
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

            // the model has its own lasers and lights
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

        private void OnWeaponStateChanged(Player.FirearmController controller)
        {
            if (!IsActive || controller.Item != _pistol) return;

            PistolWeightFactor = StanceControllerInstance.StatsHandlerInstance.PistolWeightFactor;
            PlayerStateInstance.RequestHipInaccuracyRefresh();
            AddOneHandedSway();
        }

        private void AddOneHandedSway()
        {
            ProceduralWeaponAnimation pwa = PlayerStateInstance.PWA;
            if (!pwa.IsAiming) return;

            float sway = StatsSystem.GetOneHandedPenalty(PluginConfig.RetentionAimSway.Value, StatsSystem.HandgunSkillLevel,
                Mathf.Pow(PistolWeightFactor, StatsSystem.OneHandedSwayWeightExponent));
            // start from EFT's values or this would stack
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
        /// The weapon in hands is in its final place for this frame, the hands aren't on it yet.
        /// </summary>
        public void OnWeaponPlaced(Player player)
        {
            // swap here so the real weapon already swings on its first frame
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
            // EFT resets the root every frame, so this doesn't stack
            Pose root = PoseMath.Combine(weapon, PoseMath.RelativeTo(PoseMath.Of(hands.Weapon), PoseMath.Of(hands.WeaponRootAnim)));
            hands.WeaponRootAnim.SetPositionAndRotation(root.position, root.rotation);
        }

        /// <summary>
        /// EFT has set the hand IK targets, the arms aren't solved yet.
        /// </summary>
        public void OnIkTargetsSet(Player player, float dt)
        {
            Pose view = GetView(player);

            if (_state != ERetentionState.None)
            {
                _stateTime += dt;
                if (_state == ERetentionState.LettingGo)
                    LetGo(player, view, dt);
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
                // the IK targets are on the hidden weapon, move them to the model
                leftHandReturn = Smooth((_moveProgress - LeftHandReturnStart) / (1f - LeftHandReturnStart));
                leftHand = PoseMath.Lerp(leftHand, MoveToModel(animatedLeft, realWeapon), leftHandReturn);
                animatedRight = MoveToModel(animatedRight, realWeapon);
            }

            float leftWeight = Mathf.Lerp(1f, left.solver.IKPositionWeight, leftHandReturn);
            SetIkTarget(left, view, leftHand, leftWeight);
            player.HandPosers[0].weight = leftWeight;
            _model.GripWithFingers(player);

            // the right hand waits where it is until the next gun is there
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

        // The curves drive the springs, like a stance transition. A move can start and end anywhere, so the difference
        // to the curve's own ends is blended in.
        private void MoveTowards(HeldPlacement target, Vector3Curve position, Vector3Curve rotation, float speedModifier, float dt)
        {
            _moveProgress = Mathf.Clamp01(_moveProgress + Mathf.Max(SlowestMove, _moveSpeed * speedModifier) * dt);

            // ease out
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

        // measured from the shoulder to the left hand, so any weapon is within reach and follows the arm when sprinting or leaning
        private static HeldPlacement GetPlacement(Player player, Pose view, Vector3 handFromShoulder, Vector3 euler)
        {
            Vector3 shoulder = PoseMath.RelativeTo(view, PoseMath.Of(_limbsRef(player)[0].solver.bone1.transform)).position;
            return new HeldPlacement(shoulder + handFromShoulder, PoseMath.ToTurn(Quaternion.Euler(euler)));
        }

        private void LetGo(Player player, Pose view, float dt)
        {
            if (_stateTime >= HandReturnKickTime && _stateTime - dt < HandReturnKickTime)
            {
                StanceControllerInstance.AdsAnimatorInstance.Kick(player.ProceduralWeaponAnimation, HandReturnRotationKick, HandReturnPositionKick);
                // from the hip the stance change already plays it
                if (player.ProceduralWeaponAnimation.IsAiming)
                    AudioControllerInstance.PlayADSSound(player, PluginConfig.StanceSfxModifier.Value);
            }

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

        // the body animation takes over from the IK target as its weight drops, e.g. when sprinting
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
