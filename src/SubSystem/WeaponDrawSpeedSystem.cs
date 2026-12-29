using EFT;
using EFT.InventoryLogic;
using RealismCommonLib.Events;
using RealismCommonLib.ModifierHandlers;
using UnityEngine;
using static RealismCommonLib.Plugin;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.SubSystem;

/// <summary>
/// Sets how fast the gun in the holster is drawn, normally and as a quick draw (double tap).
/// </summary>
public class WeaponDrawSpeedSystem : ISubSystem
{
    // same gain as EFT's own quick draw at level 50 (1.5 to 2), but spread over the levels
    private const float MaxQuickDrawSkillBonus = 1f / 3f;
    private const float MaxSkillLevel = 50f;

    private FloatMultiplierHandle _drawSpeed = null!;
    private BoolGateHandle _timeLimit = null!;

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
        // a rifle that isn't retained shouldn't cost the quick draw because it's slow to put away
        _timeLimit.Allowed = !PluginConfig.EnableWeaponRetention.Value;
    }

    private void OnWeaponDraw(WeaponDrawArgs args)
    {
        Player player = PlayerStateInstance.Player;

        if (player.Equipment.GetSlot(EquipmentSlot.Holster).ContainedItem != args.Weapon)
            _drawSpeed.Multiplier = 1f;
        else if (args.IsQuickDraw)
            _drawSpeed.Multiplier = GetQuickDrawSpeed(player, args.Weapon) / args.BaseSpeed;
        else
            _drawSpeed.Multiplier = PluginConfig.PistolDrawSpeed.Value * GetSwapSkillBonus(player, args);
    }

    private static float GetQuickDrawSpeed(Player player, Weapon weapon)
    {
        float skillBonus = 1f + MaxQuickDrawSkillBonus * Mathf.Clamp01(GetSkillLevel(player.Skills, weapon) / MaxSkillLevel);
        float retentionBonus = StanceControllerInstance.RetentionInstance.IsActive ? PluginConfig.RetentionQuickDrawSpeed.Value : 1f;
        return PluginConfig.QuickDrawSpeed.Value * skillBonus * retentionBonus;
    }

    // EFT's speed already has the gun's own skill in it, this adds what's missing if the other handgun skill is higher
    private static float GetSwapSkillBonus(Player player, WeaponDrawArgs args)
    {
        // no skill bonus with an injured arm
        bool isArmDamaged = player.MovementContext.PhysicalConditionIs(EPhysicalCondition.LeftArmDamaged) ||
            player.MovementContext.PhysicalConditionIs(EPhysicalCondition.RightArmDamaged);
        if (!IsHandgun(args.Weapon) || isArmDamaged) return 1f;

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
            return Mathf.Max(skills.Pistol.SummaryLevel, skills.Revolver.SummaryLevel);

        return skills.WeaponSkills.TryGetValue(weapon.GetType(), out WeaponSkill skill) ? skill.SummaryLevel : 0f;
    }

    private static bool IsHandgun(Weapon weapon) => weapon is Pistol || weapon is Revolver;
}
