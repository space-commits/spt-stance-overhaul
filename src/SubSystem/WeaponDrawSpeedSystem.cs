using AnimationSystem;
using EFT;
using EFT.InventoryLogic;
using RealismCommonLib.Events;
using RealismCommonLib.ModifierHandlers;
using UnityEngine;
using static RealismCommonLib.Plugin;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem;

/// <summary>
/// Draw speed of the gun in the holster, and the put-away before a quick draw.
/// </summary>
public class WeaponDrawSpeedSystem : ISubSystem
{
    // EFT gives this all at once at level 50 (1.5 to 2)
    private const float MaxQuickDrawSkillBonus = 1f / 3f;
    private const float MaxSkillLevel = 50f;

    // speed of this animator state on most guns
    private const float FastPutAwaySpeed = 1.5f;
    private static readonly int FastPutAwayState = UnityEngine.Animator.StringToHash("Hands.FAST IDLE TO OUT");

    private FloatMultiplierHandle _drawSpeed = null!;
    private BoolGateHandle _timeLimit = null!;
    private Player.FirearmController.Remove? _putAway; // until its animation speed is checked

    public void RunOnAwake()
    {
        _drawSpeed = StatModifiers.DrawSpeed.Add(1f);
        _timeLimit = BoolHandlers.QuickDrawTimeLimit.Add(true);
        WeaponEvents.WeaponDraw += OnWeaponDraw;
    }

    public void RunOnDestroy()
    {
        WeaponEvents.WeaponDraw -= OnWeaponDraw;
        BoolHandlers.QuickDrawTimeLimit.Remove(_timeLimit);
        StatModifiers.DrawSpeed.Remove(_drawSpeed);
    }

    public void RunOnUpdate(float deltaTime)
    {
        // a slow put-away shouldn't cancel the quick draw
        _timeLimit.Allowed = !PluginConfig.EnableWeaponRetention.Value;

        if (_putAway != null)
            CheckPutAwaySpeed(_putAway);
    }

    /// <summary>
    /// EFT expects the gun's animator to play a quick put-away at 1.5x, but some don't.
    /// </summary>
    public void OnWeaponRemoveStarted(Player.FirearmController.Remove operation, Item? next)
    {
        _putAway = null;
        if (operation.State == Player.EOperationState.Finished || !operation.Controller.CheckForFastWeaponSwitch(next)) return;
        if (!(operation.FirearmsAnimator.Animator is UnityAnimatorWrapper animator)) return;

        if (animator.Animator.HasState(FirearmsAnimator.HANDS_LAYER_INDEX, FastPutAwayState))
            _putAway = operation;
        else
            SpeedUpPutAway(animator, FastPutAwaySpeed);
    }

    // The AUGs have the state but at normal speed. Unity only gives a state's speed once it's playing or blending in
    private void CheckPutAwaySpeed(Player.FirearmController.Remove operation)
    {
        if (operation.State == Player.EOperationState.Finished || operation.Controller == null ||
            !(operation.FirearmsAnimator?.Animator is UnityAnimatorWrapper animator) || animator.Animator == null)
        {
            _putAway = null;
            return;
        }

        AnimatorStateInfo state = animator.Animator.GetNextAnimatorStateInfo(FirearmsAnimator.HANDS_LAYER_INDEX);
        if (state.fullPathHash != FastPutAwayState)
            state = animator.Animator.GetCurrentAnimatorStateInfo(FirearmsAnimator.HANDS_LAYER_INDEX);
        if (state.fullPathHash != FastPutAwayState) return;

        if (state.speed > 0f && state.speed < FastPutAwaySpeed)
            SpeedUpPutAway(animator, FastPutAwaySpeed / state.speed);
        _putAway = null;
    }

    private static void SpeedUpPutAway(IAnimator animator, float multiplier)
    {
        AnimationControllerParametersTable.SetSpeedDraw(animator, AnimationControllerParametersTable.GetFloatSpeedDraw(animator) * multiplier);
    }

    private void OnWeaponDraw(WeaponDrawArgs args)
    {
        Player player = PlayerStateInstance.Player;
        if (player.Equipment.GetSlot(EquipmentSlot.Holster).ContainedItem != args.Weapon)
        {
            _drawSpeed.Multiplier = 1f;
            return;
        }

        float speed = args.IsQuickDraw
            ? GetQuickDrawSpeed(player, args.Weapon) / args.BaseSpeed
            : PluginConfig.PistolDrawSpeed.Value * GetSwapSkillBonus(player, args);
        // EFT has already set up the drawn gun's stats, so this is its weight
        _drawSpeed.Multiplier = speed * StanceControllerInstance.StatsHandlerInstance.PistolDrawSpeedModifier;
    }

    private static float GetQuickDrawSpeed(Player player, Weapon weapon)
    {
        float skillBonus = 1f + MaxQuickDrawSkillBonus * Mathf.Clamp01(GetSkillLevel(player.Skills, weapon) / MaxSkillLevel);
        float retentionBonus = StanceControllerInstance.RetentionInstance.IsActive ? PluginConfig.RetentionQuickDrawSpeed.Value : 1f;
        return PluginConfig.QuickDrawSpeed.Value * skillBonus * retentionBonus;
    }

    // BaseSpeed already includes the gun's own skill, dividing by it swaps that for the higher handgun skill
    private static float GetSwapSkillBonus(Player player, WeaponDrawArgs args)
    {
        // same as EFT
        if (!IsHandgun(args.Weapon) || HealthStateInstance.HasInjuredArm) return 1f;

        float bonus = Mathf.Max(GetSwapBuff(player.Skills, typeof(Pistol)), GetSwapBuff(player.Skills, typeof(Revolver)));
        return (1f + bonus) / args.BaseSpeed;
    }

    private static float GetSwapBuff(SkillManager skills, System.Type weaponType)
    {
        return skills.WeaponBuffs[weaponType][EBuffId.WeaponSwapBuff].Value;
    }

    private static float GetSkillLevel(SkillManager skills, Weapon weapon)
    {
        if (IsHandgun(weapon))
            return StatsSystem.HandgunSkillLevel;

        return skills.WeaponSkills.TryGetValue(weapon.GetType(), out WeaponSkill skill) ? skill.SummaryLevel : 0f;
    }

    private static bool IsHandgun(Weapon weapon) => weapon is Pistol || weapon is Revolver;
}
