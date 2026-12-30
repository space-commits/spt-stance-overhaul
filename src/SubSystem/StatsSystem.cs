using System;
using UnityEngine;
using EFT;
using static RealismCommonLib.Plugin;

namespace StanceOverhaul.SubSystem;

public struct SpringHandlingProfile
{
    public float BaseDamping;
    /// <summary>
    ///  Max amount damping is reduced by at the lightest / best-ergo end.
    /// </summary>
    public float DampingReductionRange;

    public float BaseReturnSpeed;
    /// <summary>
    /// Max amount return speed is increased by at the lightest / best-ergo end.
    /// </summary>
    public float ReturnSpeedIncreaseRange;
}


//TODO: factor in balance
public class StatsSystem : ISubSystem
{
    private const float MinimumWeaponWeghtPerc = 0.3f;

    // Maximum ergo redfuction
    private const float MaximumErgoReduction = 0.55f;

    // Controls diminishing returns 1 = linear, > 1 = stronger diminishing returns
    private const float ErgoExponent = 2.0f;
    private const float StaminaWeightExponentRifle = 1.35f;
    private const float StaminaWeightExponentPistol = 2f;
    private const float SpeedWeightExponentRifle = 1.27f;
    private const float SpeedWeightExponentPistol = 3f;
    private const float AimWeightExponentRifle = 1.27f;
    private const float AimWeightExponentPistol = 3f;

    private const float AdsKickWeightExponentRifle = 1.25f;
    private const float AdsKickWeightExponentPistol = 1f;
    // ADS kick fires earlier on heavy guns: the threshold is unchanged up to the pivot value, then ramps down to the min at the max weight
    private const float AdsKickThresholdPivot = 6.5f;
    private const float AdsKickThresholdMaxWeight = 12f;
    private const float AdsKickThresholdMin = 0.1f;
    private const float AimSwayWeightExponent = 1.3f;
    private const float AimSwayStrengthModifier = 0.05f;
    private const float AimSwayDurationWeightExponent = 1.3f;
    private const float AimSwayDurationModifier = 0.05f;
    // penalty reduction at elite skill
    private const float MaxOneHandedReduction = 0.5f;
    // effective weights where the retention settings apply as they are
    private const float RetentionReferenceWeight = 2.8f;
    private const float PistolReferenceWeight = 0.8f;
    // 0 = weight doesn't matter, 1 = proportional
    public const float OneHandedHipfireWeightExponent = 0.65f;
    public const float OneHandedAimSpeedWeightExponent = 0.32f;
    public const float OneHandedSwayWeightExponent = 0.65f;
    private const float DrawSpeedWeightModifier = 3f;
    private const float DrawSpeedSoftness = 0.3f;

    //weight has less of a contribution beyond this point, flattens the curve on the upper end
    private const float AimSwayUpperThreshold = 6f;
    private const float AimSwaySoftness = 0.5f;

    private const float OffsetWeightExponentRifle = 1.5f;
    private const float OffsetWeightExponentPistol = 5f;

    private const float DampingWeightExponentRifle = 6f;
    private const float DampingWeightExponentPistol = 6f;
    private const float ReturnSpeedWeightExponentRifle = 20f;
    private const float ReturnSpeedWeightExponentPistol = 20f;

    private const float RifleEffWeightMin = 1f;
    private const float RifleEffWeightMax = 24f;
    private const float PistolEffWeightMin = 0.2f;
    private const float PistolEffWeightMax = 3f;

    private const float AbsoluteMinDamping = 0.72f;
    private const float AbsoluteMaxDamping = 0.84f;

    private const float AbsoluteMinReturnSpeed = 0.03f;
    private const float AbsoluteMaxReturnSpeed = 0.1f;

    private static readonly SpringHandlingProfile _defaultRifleSpringProfile = new SpringHandlingProfile
    {
        BaseDamping = 0.85f,
        DampingReductionRange = 0.09f,
        BaseReturnSpeed = 0.06f,
        ReturnSpeedIncreaseRange = 0.02f
    };

    private static readonly SpringHandlingProfile _defaultPistolSpringProfile = new SpringHandlingProfile
    {
        BaseDamping = 0.85f,
        DampingReductionRange = 0.09f,
        BaseReturnSpeed = 0.06f,
        ReturnSpeedIncreaseRange = 0.02f
    };

    public SpringHandlingProfile CurrentRifleSpringProfile => _defaultRifleSpringProfile;
    public SpringHandlingProfile CurrentPistolSpringProfile => _defaultPistolSpringProfile;

    /// <summary>
    /// Weight of the weapon after ergonomics is applied as a reducing factor.
    /// </summary>
    public float EffectiveWeaponWeight { get; private set; }

    public float StrengthWeightModifier
    {
        get
        {
            return SkillStateInstance.StrengthLevel * 0.0075f;
        }
    }

    // Returned by BindableEvent.Subscribe; invoking it unsubscribes.
    private Action? _unsubscribeStrengthLevelChanged;

    public void RunOnAwake()
    {
        WeaponStateInstance.OnWeaponStateChangedFc += UpdateStats;

        // Fires on skill level-ups and when stim buffs are applied/removed
        _unsubscribeStrengthLevelChanged = PlayerStateInstance.Player.Skills.Strength.OnLevelUp.Subscribe(CalculateEffectiveWeight);
    }

    public void RunOnDestroy()
    {
        WeaponStateInstance.OnWeaponStateChangedFc -= UpdateStats;

        _unsubscribeStrengthLevelChanged?.Invoke();
        _unsubscribeStrengthLevelChanged = null;
    }

    public void RunOnUpdate(float deltaTime)
    {
    }

    private void UpdateStats(Player.FirearmController fc)
    {
        CalculateEffectiveWeight();
    }

    private float ReduceWeightByStrength()
    {
        return Mathf.Clamp(Mathf.Pow(1f - StrengthWeightModifier, 0.4f), 0.75f, 1f);
    }

    public void CalculateEffectiveWeight()
    {
        // weapon ergonomics with the equipment penalty applied (armour, rig, backpack). EFT re-runs the weapon variables update when the penalty changes.
        var ergonomics = WeaponStateInstance.TotalErgo * (1f + PlayerStateInstance.Player.ErgonomicsPenalty);
        var weight = WeaponStateInstance.TotalWeaponWeight * ReduceWeightByStrength();
        // floor from the strength-reduced weight, so strength and ergo stack independently
        var minWeight = weight * MinimumWeaponWeghtPerc;

        float ergoNormalized = Mathf.Clamp(ergonomics / 100f, 0f, 1f);

        //east-out power curve, tweaks the diminishing returns of ergonomics on weight reduction. 
        //change exponent to tweak the curve, 1 = linear, higher the value the stronger early ergo is and less strong later ergo is
        float ergoReduction = MaximumErgoReduction * (1f - Mathf.Pow(1f - ergoNormalized, ErgoExponent));

        //reduce weight above a floor
        float excessWeight = weight - minWeight;
        float effectiveWeight = minWeight + excessWeight * (1f - ergoReduction);

        EffectiveWeaponWeight = effectiveWeight;
    }

    private float GetLightnessFactor(float exponent)
    {
        bool isPistol = WeaponStateInstance.TreatAsPistol;
        float min = isPistol ? PistolEffWeightMin : RifleEffWeightMin;
        float max = isPistol ? PistolEffWeightMax : RifleEffWeightMax;

        float normalizedWeight = Mathf.Clamp01((EffectiveWeaponWeight - min) / (max - min)); // 0=lightest,1=heaviest
        return Mathf.Pow(1f - normalizedWeight, exponent); // 0=heaviest, 1=lightest
    }

    public float GetSpringDamping(float stanceDampingModifier = 1f)
    {
        var springProfile = WeaponStateInstance.TreatAsPistol ? CurrentPistolSpringProfile : CurrentRifleSpringProfile;
        var exponent = WeaponStateInstance.TreatAsPistol ? DampingWeightExponentPistol : DampingWeightExponentRifle;
        var lightnessFactor = GetLightnessFactor(exponent);

        var configModifier = WeaponStateInstance.TreatAsPistol ? PluginConfig.StancePistolDampingModifier.Value : PluginConfig.StanceRifleDampingModifier.Value;
        var damping = (springProfile.BaseDamping - springProfile.DampingReductionRange * lightnessFactor * stanceDampingModifier) * configModifier;

        return Mathf.Clamp(damping, AbsoluteMinDamping, AbsoluteMaxDamping);
    }

    public float GetSpringReturnSpeed(float stanceReturnSpeedModifier = 1f)
    {
        var springProfile = WeaponStateInstance.TreatAsPistol ? CurrentPistolSpringProfile : CurrentRifleSpringProfile;
        var exponent = WeaponStateInstance.TreatAsPistol ? ReturnSpeedWeightExponentPistol : ReturnSpeedWeightExponentRifle;
        var lightnessFactor = GetLightnessFactor(exponent);

        var configModifier = WeaponStateInstance.TreatAsPistol ? PluginConfig.StancePistolReturnSpeedModifier.Value : PluginConfig.StanceRifleReturnSpeedModifier.Value;
        var returnSpeed = (springProfile.BaseReturnSpeed + springProfile.ReturnSpeedIncreaseRange * lightnessFactor * stanceReturnSpeedModifier) * configModifier;

        return Mathf.Clamp(returnSpeed, AbsoluteMinReturnSpeed, AbsoluteMaxReturnSpeed);
    }

    public float GetDrainRate(float baseDrainRate)
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? StaminaWeightExponentPistol : StaminaWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? 0.3f : 0.15f;
        return baseDrainRate + weightFactor * modifier;
    }

    public float GetRegenerationRate(float baseRegenRate)
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? StaminaWeightExponentPistol : StaminaWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? 0.3f : 0.15f;
        return baseRegenRate / (1 + weightFactor * modifier);
    }

    public float GetStanceSpeedModifier(float baseStanceSpeed)
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? SpeedWeightExponentPistol : SpeedWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? 0.28f : 0.15f;
        return baseStanceSpeed / (1 + weightFactor * modifier);
    }

    public float GetAltAimSpeedModifier(float baseStanceSpeed)
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? AimWeightExponentPistol : AimWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? 0.28f : 0.25f;
        return baseStanceSpeed / (1 + weightFactor * modifier);
    }

    /// <summary>
    /// Alt aim ADS kick: grows with effective weight, so light, high-ergo weapons kick less than heavy, low-ergo ones.
    /// </summary>
    public float GetAdsKickModifier(float baseKick)
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? AdsKickWeightExponentPistol : AdsKickWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? 1f : 0.15f;
        return baseKick * (1 + weightFactor * modifier);
    }

    /// <summary>
    /// ADS progress the alt aim ADS kick fires at: the base up to the knee, then linearly down to the min at the max weight.
    /// </summary>
    public float GetAdsKickThreshold(float baseThreshold)
    {
        float t = Mathf.InverseLerp(AdsKickThresholdPivot, AdsKickThresholdMaxWeight, EffectiveWeaponWeight);
        return Mathf.Lerp(baseThreshold, AdsKickThresholdMin, t);
    }

    /// <summary>
    /// Alt aim ADS sway strength (EFT's _aimSwayStrength, 0-1): every gun gets the base, heavier, lower-ergo guns get more.
    /// </summary>
    public float GetAimSwayStrength(float baseStrength)
    {
        var weightFactor = Mathf.Pow(SoftCapWeight(EffectiveWeaponWeight, AimSwayUpperThreshold, AimSwaySoftness), AimSwayWeightExponent);
        return baseStrength + weightFactor * AimSwayStrengthModifier;
    }

    /// <summary>
    /// How long (seconds) EFT feeds the ADS sway push in: heavier, lower-ergo guns longer, so their sway is slower and lasts longer.
    /// </summary>
    public float GetAimSwayDuration(float baseDuration)
    {
        var weightFactor = Mathf.Pow(SoftCapWeight(EffectiveWeaponWeight, AimSwayUpperThreshold, AimSwaySoftness), AimSwayDurationWeightExponent);
        return baseDuration + weightFactor * AimSwayDurationModifier;
    }

    /// <summary>
    /// Weight is unchanged up to the threshold, then each extra kg counts less (logarithmic).
    /// Softness is roughly how much extra weight still counts nearly in full before it flattens.
    /// </summary>
    private static float SoftCapWeight(float weight, float threshold, float softness)
    {
        if (weight <= threshold) return weight;
        return threshold + softness * Mathf.Log(1f + (weight - threshold) / softness);
    }

    // 1 = at the reference weight, 2 = twice as heavy
    public float RetainedWeightFactor => EffectiveWeaponWeight / RetentionReferenceWeight;
    public float PistolWeightFactor => EffectiveWeaponWeight / PistolReferenceWeight;

    // 1 at the reference weight, lower for heavier pistols
    public float PistolDrawSpeedModifier
    {
        get
        {
            float weight = SoftCapWeight(EffectiveWeaponWeight, PistolReferenceWeight, DrawSpeedSoftness);
            return (1f + PistolReferenceWeight * DrawSpeedWeightModifier) / (1f + weight * DrawSpeedWeightModifier);
        }
    }

    /// <summary>
    /// The higher of Pistols and Revolvers.
    /// </summary>
    public static float HandgunSkillLevel
    {
        get
        {
            SkillManager skills = PlayerStateInstance.Player.Skills;
            return Mathf.Max(skills.Pistol.SummaryLevel, skills.Revolver.SummaryLevel);
        }
    }

    /// <summary>
    /// Multiplier for one-handed pistol use, 1 = twice as bad. Halved at elite skill.
    /// </summary>
    public static float GetOneHandedPenalty(float basePenalty, float skillLevel, float weightFactor = 1f)
    {
        float skillFactor = Mathf.Clamp01(skillLevel / 51f);
        // settings can also make it a bonus
        return Mathf.Max(1f + basePenalty * (1f - MaxOneHandedReduction * skillFactor) * weightFactor, 0.1f);
    }

    /// <summary>
    /// Same for speeds. Scales the time it takes, so a heavy gun can't bring it to 0.
    /// </summary>
    public static float GetOneHandedSpeed(float speedModifier, float skillLevel, float weightFactor)
    {
        return 1f / GetOneHandedPenalty(1f / speedModifier - 1f, skillLevel, weightFactor);
    }

    public float GetWeaponOffset()
    {
        var weightExp = WeaponStateInstance.TreatAsPistol ? OffsetWeightExponentPistol : OffsetWeightExponentRifle;
        var weightFactor = Mathf.Pow(EffectiveWeaponWeight, weightExp);
        var modifier = WeaponStateInstance.TreatAsPistol ? -0.4f : -0.45f;
        return Mathf.Clamp(weightFactor * modifier, -5f, -0.5f);
    }

    /// <summary>
    /// The arm stamina that idle and stance drain stop at, scaled by Endurance: the base at level 0, rising linearly
    /// to base × (1 + MaxEnduranceArmStaminaFloorBonus) at elite.
    /// </summary>
    public float GetMinimumArmStamina(float baseValue)
    {
        float enduranceFactor = Mathf.Clamp01(SkillStateInstance.EndurancLevel / 51f);
        return Mathf.Max(baseValue * (1f + enduranceFactor), baseValue);
    }

    /// <summary>
    /// Maximum weapon weight for tac sprint: Strength raises the configured limit, but the raised value is capped at 7.5 kg.
    /// The cap only limits the Strength bonus, so a configured limit above 7.5 is never lowered.
    /// </summary>
    public float GetTacSprintStrengthWeightValue(float baseValue)
    {
        return Mathf.Max(baseValue, Mathf.Min(baseValue * (1f + StrengthWeightModifier), 7.5f));
    }

    /// <summary>
    /// Minimum weapon ergonomics for tac sprint: Strength lowers the configured requirement, down to no less than 10.
    /// Compare it with the gun's own ergonomics (WeaponState.TotalErgo), not the gear-adjusted value.
    /// </summary>
    public float GetTacSprintStrengthErgoValue(float baseValue)
    {
        return Mathf.Max(baseValue * (1f - StrengthWeightModifier), 10f);
    }
}