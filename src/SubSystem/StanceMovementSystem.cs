using RealismCommonLib.ModifierHandlers;
using StanceOverhaul.Events;
using StanceOverhaul.Stances;
using Comfort.Common;
using static RealismCommonLib.Plugin;
using static StanceOverhaul.Plugin;
using EFT;

namespace StanceOverhaul.SubSystem
{

    //TODO weapon stats should affect this
    internal class StanceMovementSystem : ISubSystem
    {
        private FloatMultiplierHandle _walkSpeed;
        private FloatMultiplierHandle _sprintSpeed;
        private FloatMultiplierHandle _preSprintAccelSpeed;
        private FloatMultiplierHandle _sprintAccelSpeed;

        public void RunOnAwake()
        {
            StanceEvents.OnStanceEntered += OnStanceEntered;
            StanceEvents.OnStanceExited += OnStanceExited;
            StanceEvents.OnTacSprintStarted += OnExternalStateChange;
            StanceEvents.OnTacSprintEnded += OnExternalStateChange;
            StanceEvents.OnWeaponRetentionChanged += OnExternalStateChange;
            RealismCommonLib.Events.PlayerEvents.OnWeaponEquipped += OnExternalStateChange;
            RealismCommonLib.Events.PlayerEvents.AimStateChanged += OnExternalStateChange;
            // EFT overwrites SprintAcceleration and PreSprintAcceleration when it recalculates weight, re-apply the bonuses
            RealismCommonLib.Events.PlayerEvents.OnWeightUpdated += OnExternalStateChange;

            _walkSpeed = StatModifiers.WalkSpeedModifier.Add(1f);
            _sprintSpeed = StatModifiers.SprintSpeedModifier.Add(1f);
            _preSprintAccelSpeed = StatModifiers.PreSprintAccelModifier.Add(1f);
            _sprintAccelSpeed = StatModifiers.SprintAccelModifier.Add(1f);
        }

        public void RunOnDestroy()
        {
            StanceEvents.OnStanceEntered -= OnStanceEntered;
            StanceEvents.OnStanceExited -= OnStanceExited;
            StanceEvents.OnTacSprintStarted -= OnExternalStateChange;
            StanceEvents.OnTacSprintEnded -= OnExternalStateChange;
            StanceEvents.OnWeaponRetentionChanged -= OnExternalStateChange;
            RealismCommonLib.Events.PlayerEvents.OnWeaponEquipped -= OnExternalStateChange;
            RealismCommonLib.Events.PlayerEvents.AimStateChanged -= OnExternalStateChange;
            RealismCommonLib.Events.PlayerEvents.OnWeightUpdated -= OnExternalStateChange;

            StatModifiers.WalkSpeedModifier.Remove(_walkSpeed);
            StatModifiers.SprintSpeedModifier.Remove(_sprintSpeed);
            StatModifiers.PreSprintAccelModifier.Remove(_preSprintAccelSpeed);
            StatModifiers.SprintAccelModifier.Remove(_sprintAccelSpeed);
        }

        public void RunOnUpdate(float deltaTime)
        {
        }

        private void OnExternalStateChange()
        {
            OnStanceEntered(StanceControllerInstance.CurrentStance ?? null);
        }

        private void OnStanceEntered(IStance? stance)
        {
            var physical = PlayerStateInstance.Player?.Physical;
            if (physical == null) return;

            //TODO: if in future tac sprint can be done wihout a stance, this will need to be handled in this method and still apply bonuses rather than short circuiting
            stance = StanceUtils.GetBonusStance(stance);
            if (stance == null)
            {
                ResetBonuses();
                return;
            }

            GlobalConfiguration.InertiaSettings inertia = Singleton<GlobalConfiguration>.Instance.Inertia;

            //Todo: move to common lib
            physical.SprintAcceleration = inertia.SprintAccelerationLimits.InverseLerp(physical.Inertia);
            physical.PreSprintAcceleration = inertia.PreSprintAccelerationLimits.Evaluate(physical.Inertia);

            float tacSprintAccelBonus = StanceControllerInstance.IsDoingTacSprint ? PluginConfig.TacSprintAccelBonus.Value : 1f;
            bool stanceSpeedChanges = PluginConfig.EnableStanceMovementSpeedChanges.Value;
            float stanceAccelBonus = stanceSpeedChanges ? stance.SprintAccelBonus : 1f;

            //Todo: move to common lib
            physical.SprintAcceleration *= stanceAccelBonus * tacSprintAccelBonus;
            physical.PreSprintAcceleration *= stanceAccelBonus * tacSprintAccelBonus;

            _walkSpeed.Multiplier = stanceSpeedChanges ? stance.WalkSpeedBonus : 1f;

            float tacSprintSpeedBonus = StanceControllerInstance.IsDoingTacSprint ? PluginConfig.TacSprintSpeedBonus.Value : 1f;
            _sprintSpeed.Multiplier = tacSprintSpeedBonus * (stanceSpeedChanges ? stance.SprintSpeedBonus : 1f);

            //ModLogger.LogWarning($"WalkSpeedBonus={stance.WalkSpeedBonus}, SprintAccelBonus={stance.SprintAccelBonus}, IsDoingTacSprint={StanceControllerInstance.IsDoingTacSprint}, TacSprintAccelBonus={tacSprintAccelBonus}, TacSprintSpeedBonus={PluginConfig.TacSprintSpeedBonus.Value}");

            // _preSprintAccelSpeed.Multiplier = stance.SprintAccelBonus; //*  IsDoingTacSprint ? TAC_SPRINT_ACCEL : 1f;
            // _sprintAccelSpeed.Multiplier = stance.SprintAccelBonus; // *  IsDoingTacSprint ? TAC_SPRINT_ACCEL : 1f;

            //_sprintSpeed.Multiplier = IsDoingTacSprint ? TAC_SPRINT_SPEED_BONUS * (1f + PlayerStateInstance.Player.Skills.EnduranceBuffRestoration.Value) : 1f;
        }

        // still goes through GetBonusStance, the retention debuffs outlive their stance
        private void OnStanceExited()
        {
            OnStanceEntered(null);
        }

        private void ResetBonuses()
        {
            var physical = PlayerStateInstance.Player?.Physical;
            if (physical == null) return;

            GlobalConfiguration.InertiaSettings inertia = Singleton<GlobalConfiguration>.Instance.Inertia;

            physical.SprintAcceleration = inertia.SprintAccelerationLimits.InverseLerp(physical.Inertia);
            physical.PreSprintAcceleration = inertia.PreSprintAccelerationLimits.Evaluate(physical.Inertia);

            _walkSpeed.Multiplier = 1f;
            _sprintSpeed.Multiplier = 1f;
            // _preSprintAccelSpeed.Multiplier = 1f;
            // _sprintAccelSpeed.Multiplier = 1f;
        }
    }
}
