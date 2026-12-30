using StanceOverhaul.Enums;
using StanceOverhaul.SubSystem;
using StanceOverhaul.SubSystem.Retention;
using UnityEngine;
using static StanceOverhaul.Plugin;

namespace StanceOverhaul.Stances;

/// <summary>
/// Pistol Compress while a weapon is held in the left hand, with its own pose and debuffs instead of buffs.
/// Has the same stance type, so checks for the pistol stance include it.
/// </summary>
public class PistolRetention : PistolCompress
{
    public override EStanceStaminaType StaminaMode => EStanceStaminaType.Freeze;
    public override float StaminaRate => 0f;

    // movement scales with the retained weapon's weight, shooting with the pistol's
    public override float WalkSpeedBonus => GetMoveSpeed(PluginConfig.PistolRetentionWalkSpeed.Value);
    public override float SprintSpeedBonus => GetMoveSpeed(PluginConfig.PistolRetentionSprintSpeed.Value);
    public override float SprintAccelBonus => GetMoveSpeed(PluginConfig.PistolRetentionSprintAccel.Value);
    public override float HipfireBonus =>
        StatsSystem.GetOneHandedPenalty(PluginConfig.PistolRetentionHipfire.Value - 1f, StatsSystem.HandgunSkillLevel,
            Mathf.Pow(Retention.PistolWeightFactor, StatsSystem.OneHandedHipfireWeightExponent));
    public override float AimSpeedBonus =>
        StatsSystem.GetOneHandedSpeed(PluginConfig.PistolRetentionAimSpeed.Value, StatsSystem.HandgunSkillLevel,
            Mathf.Pow(Retention.PistolWeightFactor, StatsSystem.OneHandedAimSpeedWeightExponent));

    private static WeaponRetentionSystem Retention => StanceControllerInstance.RetentionInstance;

    public PistolRetention() : base("pistol_retention") { }

    // strength is already in the weight
    private static float GetMoveSpeed(float modifier) => StatsSystem.GetOneHandedSpeed(modifier, 0f, Retention.RetainedWeightFactor);
}
