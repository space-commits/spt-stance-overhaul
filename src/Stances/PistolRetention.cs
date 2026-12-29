using StanceOverhaul.Enums;

namespace StanceOverhaul.Stances;

/// <summary>
/// Pistol Compress while a weapon is held in the left hand: its own pose, and debuffs instead of buffs.
/// Shares the stance type, so everything that checks for the pistol stance treats them the same.
/// </summary>
public class PistolRetention : PistolCompress
{
    public override EStanceStaminaType StaminaMode => EStanceStaminaType.Freeze;
    public override float StaminaRate => 0f;

    public override float WalkSpeedBonus => PluginConfig.PistolRetentionWalkSpeed.Value;
    public override float SprintSpeedBonus => PluginConfig.PistolRetentionSprintSpeed.Value;
    public override float SprintAccelBonus => PluginConfig.PistolRetentionSprintAccel.Value;
    public override float HipfireBonus => PluginConfig.PistolRetentionHipfire.Value;
    public override float AimSpeedBonus => PluginConfig.PistolRetentionAimSpeed.Value;

    public PistolRetention() : base("pistol_retention") { }
}
