using BepInEx.Configuration;
using StanceOverhaul.Enums;
using System;
using UnityEngine;
using static MineDirectional;


namespace StanceOverhaul
{
    internal static class PluginConfig
    {

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public static ConfigEntry<float> test1 { get; set; }
        public static ConfigEntry<float> test2 { get; set; }
        public static ConfigEntry<float> test3 { get; set; }
        public static ConfigEntry<float> test4 { get; set; }
        public static ConfigEntry<float> test5 { get; set; }
        public static ConfigEntry<float> test6 { get; set; }
        public static ConfigEntry<float> test7 { get; set; }
        public static ConfigEntry<float> test8 { get; set; }
        public static ConfigEntry<float> test9 { get; set; }
        public static ConfigEntry<float> test10 { get; set; }
        public static ConfigEntry<float> test11 { get; set; }
        public static ConfigEntry<float> test12 { get; set; }
        public static ConfigEntry<float> test13 { get; set; }
        public static ConfigEntry<float> test14 { get; set; }
        public static ConfigEntry<float> test15 { get; set; }
        public static ConfigEntry<float> test16 { get; set; }
        public static ConfigEntry<float> test17 { get; set; }
        public static ConfigEntry<float> test18 { get; set; }
        public static ConfigEntry<float> test19 { get; set; }
        public static ConfigEntry<float> test20 { get; set; }

        // Movement Speed Bonuses and Stamina Rates
        public static ConfigEntry<float> ActiveAimWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> ActiveAimHipfireBonus { get; set; }
        public static ConfigEntry<float> ActiveAimSprintAccelBonus { get; set; }
        public static ConfigEntry<float> ActiveAimStaminaRate { get; set; }
        public static ConfigEntry<float> HighReadyWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> HighReadySprintAccelBonus { get; set; }
        public static ConfigEntry<float> HighReadyStaminaRate { get; set; }
        public static ConfigEntry<float> LowReadyWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> LowReadySprintAccelBonus { get; set; }
        public static ConfigEntry<float> LowReadyStaminaRate { get; set; }
        public static ConfigEntry<float> ShortStockWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> ShortStockSprintAccelBonus { get; set; }
        public static ConfigEntry<float> ShortStockStaminaRate { get; set; }
        public static ConfigEntry<float> ShortStockHipfireBonus { get; set; }
        public static ConfigEntry<float> PatrolWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> PatrolSprintAccelBonus { get; set; }
        public static ConfigEntry<float> PatrolStaminaRate { get; set; }
        public static ConfigEntry<float> PatrolSearchSpeedBonus { get; set; }
        public static ConfigEntry<float> LeftShoulderWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> LeftShoulderSprintAccelBonus { get; set; }
        public static ConfigEntry<float> LeftShoulderStaminaRate { get; set; }
        public static ConfigEntry<float> LeftShoulderHipfireBonus { get; set; }

        // Active Aim Transitions
        public static ConfigEntry<float> ActiveAimBlendThresholdLowReady { get; set; }
        public static ConfigEntry<float> ActiveAimBlendThresholdHighReady { get; set; }
        public static ConfigEntry<float> ActiveAimBlendThresholdLeftShoulder { get; set; }
        public static ConfigEntry<float> ActiveAimBlendThresholdPatrol { get; set; }
        public static ConfigEntry<float> ActiveAimBlendThresholdShortStock { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromLowReady { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromHighReady { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromLeftShoulder { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromPatrol { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromShortStock { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToLowReady { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToHighReady { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToLeftShoulder { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToPatrol { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToShortStock { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionFromIdle { get; set; }
        public static ConfigEntry<float> ActiveAimTransitionToIdle { get; set; }
        public static ConfigEntry<float> ActiveAimSpeedModifier { get; set; }
        public static ConfigEntry<float> ActiveAimMagazineReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> ActiveAimWeaponManipSpeedModifier { get; set; }
        public static ConfigEntry<float> ActiveAimPumpBoltSpeedModifier { get; set; }

        // High Ready Transitions
        public static ConfigEntry<float> HighReadyBlendThresholdActiveAim { get; set; }
        public static ConfigEntry<float> HighReadyBlendThresholdLowReady { get; set; }
        public static ConfigEntry<float> HighReadyBlendThresholdLeftShoulder { get; set; }
        public static ConfigEntry<float> HighReadyBlendThresholdPatrol { get; set; }
        public static ConfigEntry<float> HighReadyBlendThresholdShortStock { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromActiveAim { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromLowReady { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromLeftShoulder { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromPatrol { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromShortStock { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToActiveAim { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToLowReady { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToLeftShoulder { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToPatrol { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToShortStock { get; set; }
        public static ConfigEntry<float> HighReadyTransitionFromIdle { get; set; }
        public static ConfigEntry<float> HighReadyTransitionToIdle { get; set; }
        public static ConfigEntry<float> HighReadySpeedModifier { get; set; }
        public static ConfigEntry<float> HighReadyMagazineReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> HighReadyTubeReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> HighReadyTopReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> HighReadyWeaponManipSpeedModifier { get; set; }

        // Low Ready Transitions
        public static ConfigEntry<float> LowReadyBlendThresholdActiveAim { get; set; }
        public static ConfigEntry<float> LowReadyBlendThresholdHighReady { get; set; }
        public static ConfigEntry<float> LowReadyBlendThresholdLeftShoulder { get; set; }
        public static ConfigEntry<float> LowReadyBlendThresholdPatrol { get; set; }
        public static ConfigEntry<float> LowReadyBlendThresholdShortStock { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromActiveAim { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromHighReady { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromLeftShoulder { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromPatrol { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromShortStock { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToActiveAim { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToHighReady { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToLeftShoulder { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToPatrol { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToShortStock { get; set; }
        public static ConfigEntry<float> LowReadyTransitionFromIdle { get; set; }
        public static ConfigEntry<float> LowReadyTransitionToIdle { get; set; }
        public static ConfigEntry<float> LowReadySpeedModifier { get; set; }
        public static ConfigEntry<float> LowReadyMagazineReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> LowReadyTubeReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> LowReadyTopReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> LowReadyWeaponManipSpeedModifier { get; set; }

        // Short-Stock Transitions
        public static ConfigEntry<float> ShortStockBlendThresholdActiveAim { get; set; }
        public static ConfigEntry<float> ShortStockBlendThresholdHighReady { get; set; }
        public static ConfigEntry<float> ShortStockBlendThresholdLowReady { get; set; }
        public static ConfigEntry<float> ShortStockBlendThresholdPatrol { get; set; }
        public static ConfigEntry<float> ShortStockBlendThresholdLeftShoulder { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromActiveAim { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromHighReady { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromLowReady { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromPatrol { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromLeftShoulder { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToActiveAim { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToHighReady { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToLowReady { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToPatrol { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToLeftShoulder { get; set; }
        public static ConfigEntry<float> ShortStockTransitionFromIdle { get; set; }
        public static ConfigEntry<float> ShortStockTransitionToIdle { get; set; }
        public static ConfigEntry<float> ShortStockSpeedModifier { get; set; }
        public static ConfigEntry<float> ShortStockPumpBoltSpeedModifier { get; set; }

        // Patrol Stance Transitions
        public static ConfigEntry<float> PatrolBlendThresholdActiveAim { get; set; }
        public static ConfigEntry<float> PatrolBlendThresholdHighReady { get; set; }
        public static ConfigEntry<float> PatrolBlendThresholdLowReady { get; set; }
        public static ConfigEntry<float> PatrolBlendThresholdLeftShoulder { get; set; }
        public static ConfigEntry<float> PatrolBlendThresholdShortStock { get; set; }
        public static ConfigEntry<float> PatrolBlendThresholdPistol { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromActiveAim { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromPistol { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromHighReady { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromLowReady { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromLeftShoulder { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromShortStock { get; set; }
        public static ConfigEntry<float> PatrolTransitionToActiveAim { get; set; }
        public static ConfigEntry<float> PatrolTransitionToPistol { get; set; }
        public static ConfigEntry<float> PatrolTransitionToHighReady { get; set; }
        public static ConfigEntry<float> PatrolTransitionToLowReady { get; set; }
        public static ConfigEntry<float> PatrolTransitionToLeftShoulder { get; set; }
        public static ConfigEntry<float> PatrolTransitionToShortStock { get; set; }
        public static ConfigEntry<float> PatrolTransitionFromIdle { get; set; }
        public static ConfigEntry<float> PatrolTransitionToIdle { get; set; }
        public static ConfigEntry<float> PatrolSpeedModifier { get; set; }

        // Left Shoulder Transitions
        public static ConfigEntry<float> LeftShoulderBlendThresholdActiveAim { get; set; }
        public static ConfigEntry<float> LeftShoulderBlendThresholdHighReady { get; set; }
        public static ConfigEntry<float> LeftShoulderBlendThresholdLowReady { get; set; }
        public static ConfigEntry<float> LeftShoulderBlendThresholdPatrol { get; set; }
        public static ConfigEntry<float>? LeftShoulderBlendThresholdShortStock { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionFromActiveAim { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionFromHighReady { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionFromLowReady { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionFromPatrol { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionFromShortStock { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionToActiveAim { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionToHighReady { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionToLowReady { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionToPatrol { get; set; }
        public static ConfigEntry<float>? LeftShoulderTransitionToShortStock { get; set; }
        public static ConfigEntry<float> LeftShoulderTransitionFromIdle { get; set; }
        public static ConfigEntry<float> LeftShoulderTransitionToIdle { get; set; }
        public static ConfigEntry<float> LeftShoulderSpeedModifier { get; set; }
        public static ConfigEntry<float> LeftShoulderPumpBoltSpeedModifier { get; set; }

        public static ConfigEntry<float> PistolSpeedModifier { get; set; }
        public static ConfigEntry<float> PistolPatrolBlendModifier { get; set; }
        public static ConfigEntry<float> PistolTransitionFromIdle { get; set; }
        public static ConfigEntry<float> PistolTransitionFromPatrol { get; set; }
        public static ConfigEntry<float> PistolTransitionToIdle { get; set; }
        public static ConfigEntry<float> PistolTransitionToPatrol { get; set; }
        public static ConfigEntry<float> PistolStaminaRate { get; set; }
        public static ConfigEntry<float> PistolWalkSpeedBonus { get; set; }
        public static ConfigEntry<float> PistolSprintAccelBonus { get; set; }
        public static ConfigEntry<float> PistolHipfireBonus { get; set; }
        public static ConfigEntry<float> PistolRetentionWalkSpeed { get; set; }
        public static ConfigEntry<float> PistolRetentionSprintSpeed { get; set; }
        public static ConfigEntry<float> PistolRetentionSprintAccel { get; set; }
        public static ConfigEntry<float> PistolRetentionHipfire { get; set; }
        public static ConfigEntry<float> PistolRetentionAimSpeed { get; set; }
        public static ConfigEntry<float> PistolMagazineReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> PistolRevolverReloadSpeedModifier { get; set; }
        public static ConfigEntry<float> PistolWeaponManipSpeedModifier { get; set; }
        public static ConfigEntry<float> PistolDrawSpeed { get; set; }
        public static ConfigEntry<float> QuickDrawSpeed { get; set; }

        public static ConfigEntry<KeyboardShortcut> ActiveAimKeybind { get; set; }
        public static ConfigEntry<KeyboardShortcut> LowReadyKeybind { get; set; }
        public static ConfigEntry<KeyboardShortcut> HighReadyKeybind { get; set; }
        public static ConfigEntry<KeyboardShortcut> ShortStockKeybind { get; set; }
        public static ConfigEntry<KeyboardShortcut> PatrolKeybind { get; set; }
        public static ConfigEntry<KeyboardShortcut> MeleeKeybind { get; set; } = null!;
        public static ConfigEntry<KeyboardShortcut> StanceWheelComboKeyBind { get; set; } = null!;
        public static ConfigEntry<KeyboardShortcut> StanceSelectorKeybind { get; set; } = null!;
        public static ConfigEntry<float> StanceSelectorSensitivity { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelUpStance { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelUpperLeftStance { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelLowerLeftStance { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelDownStance { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelUpperRightStance { get; set; } = null!;
        public static ConfigEntry<EWheelStance> WheelLowerRightStance { get; set; } = null!;

        public static ConfigEntry<bool> EnableWeaponRetention { get; set; } = null!;
        public static ConfigEntry<float> RetentionMaxWeight { get; set; } = null!;
        public static ConfigEntry<float> RetentionSpeed { get; set; } = null!;
        public static ConfigEntry<float> RetentionAimSway { get; set; } = null!;
        public static ConfigEntry<float> RetentionRecoil { get; set; } = null!;
        public static ConfigEntry<float> RetentionQuickDrawSpeed { get; set; } = null!;
        public static ConfigEntry<Vector3> RetentionSprintPosition { get; set; } = null!;
        public static ConfigEntry<Vector3> RetentionSprintRotation { get; set; } = null!;
        public static ConfigEntry<float> StanceSfxModifier { get; set; } = null!;
        public static ConfigEntry<float> AimSwayModifier { get; set; } = null!;
        public static ConfigEntry<bool> EnableAnimationFixes { get; set; } = null!;
        public static ConfigEntry<bool> OverrideCollision { get; set; } = null!;
        public static ConfigEntry<bool> OverrideMounting { get; set; } = null!;
        public static ConfigEntry<bool> UseMouseWheelStance { get; set; } = null!;
        public static ConfigEntry<bool> UseMouseWheelPlusKey { get; set; } = null!;

        public static ConfigEntry<bool> EnableFSAimBlock { get; set; } = null!;
        public static ConfigEntry<bool> EnableNVGAimBlock { get; set; } = null!;
        public static ConfigEntry<bool> EnableThermalAimBlock { get; set; } = null!;

        public static ConfigEntry<bool> EnableMountUI { get; set; }
        public static ConfigEntry<bool> ToggleActiveAim { get; set; }
        public static ConfigEntry<bool> EnableAltAim { get; set; }
        public static ConfigEntry<float> AdsInSpeed { get; set; }
        public static ConfigEntry<float> AdsOutSpeed { get; set; }
        public static ConfigEntry<float> PistolAdsInSpeed { get; set; }
        public static ConfigEntry<float> PistolAdsOutSpeed { get; set; }
        public static ConfigEntry<bool> EnableIdleStamDrain { get; set; }
        public static ConfigEntry<float> StamDrainModi { get; set; }
        public static ConfigEntry<float> StamRegenRate { get; set; }
        public static ConfigEntry<bool> EnableStanceStamChanges { get; set; }
        public static ConfigEntry<bool> EnableReloadSpeedChanges { get; set; }
        public static ConfigEntry<bool> EnableStanceMovementSpeedChanges { get; set; }
        public static ConfigEntry<bool> EnableTacSprint { get; set; }
        public static ConfigEntry<float> TacSprintSpeedBonus { get; set; }
        public static ConfigEntry<float> TacSprintAccelBonus { get; set; }
        public static ConfigEntry<float> TacSprintDrainRate { get; set; }
        public static ConfigEntry<float> TacSprintWeightLimit { get; set; }
        public static ConfigEntry<float> TacSprintBullpupWeightLimit { get; set; }
        public static ConfigEntry<float> TacSprintErgoLimit { get; set; }
        public static ConfigEntry<bool> BlockFiring { get; set; }
        public static ConfigEntry<float> FireQueueReleaseWeight { get; set; }
        public static ConfigEntry<bool> RememberStanceFiring { get; set; }
        public static ConfigEntry<bool> RememberStanceItem { get; set; }
        public static ConfigEntry<bool> LeanLeftTogglesLeftShoulder { get; set; }
        public static ConfigEntry<bool> EnableExtraProcEffects { get; set; }
        public static ConfigEntry<bool> FixDeviceAlignment { get; set; }
        public static ConfigEntry<bool> UseAnimationElbow { get; set; }
        public static ConfigEntry<float> StanceBlendSpeed { get; set; }
        public static ConfigEntry<float> GlobalStanceSpeed { get; set; }
        public static ConfigEntry<float> StanceRifleDampingModifier { get; set; }
        public static ConfigEntry<float> StancePistolDampingModifier { get; set; }
        public static ConfigEntry<float> StanceRifleReturnSpeedModifier { get; set; }
        public static ConfigEntry<float> StancePistolReturnSpeedModifier { get; set; }

        public static ConfigEntry<float> RifleOffsetX { get; set; }
        public static ConfigEntry<float> RifleOffsetY { get; set; }
        public static ConfigEntry<float> RifleOffsetZ { get; set; }
        public static ConfigEntry<float> PistolOffsetX { get; set; }
        public static ConfigEntry<float> PistolOffsetY { get; set; }
        public static ConfigEntry<float> PistolOffsetZ { get; set; }

        // Device bonuses
        public static ConfigEntry<float> NVGIRLaserBonus { get; set; }
        public static ConfigEntry<float> NVGIRLightWithLaserBonus { get; set; }
        public static ConfigEntry<float> NVGIRLightBonus { get; set; }
        public static ConfigEntry<float> NVGWhiteLightBonus { get; set; }
        public static ConfigEntry<float> ThermalDeviceBonus { get; set; }
        public static ConfigEntry<float> NormalVisibleLaserBonus { get; set; }
        public static ConfigEntry<float> NormalWhiteLightWithLaserBonus { get; set; }
        public static ConfigEntry<float> NormalWhiteLightBonus { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        public static void InitConfigBindings(ConfigFile config)
        {
            string dev = "0. Dev.";
            string general = "1. General.";
            string aiming = "2. Aiming.";
            string stanceSpeed = "3. Stance Speed.";
            string stamina = "4. Stamina.";
            string movement = "5. Movement.";
            string weapAimAndPos = "6. Offsets.";
            string deviceBonuses = "7. Device Bonuses.";
            string controls = "8. Controls.";
            string stanceWheel = "9. Stance Selection Wheel.";
            string activeAim = "10. Active Aim.";
            string highReady = "11. High Ready.";
            string lowReady = "12. Low Ready.";
            string shortStock = "13. Short-Stocking.";
            string patrol = "14. Patrol Stance.";
            string leftShoulder = "15. Left Shoulder.";
            string pistol = "16. Pistol Stance.";
            string retention = "17. Weapon Retention.";



            test1 = config.Bind<float>(dev, "test 1", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 170, IsAdvanced = true, Browsable = true }));
            test2 = config.Bind<float>(dev, "test 2", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 160, IsAdvanced = true, Browsable = true }));
            test3 = config.Bind<float>(dev, "test 3", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 150, IsAdvanced = true, Browsable = true }));
            test4 = config.Bind<float>(dev, "test 4", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 140, IsAdvanced = true, Browsable = true }));
            test5 = config.Bind<float>(dev, "test 5", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 130, IsAdvanced = true, Browsable = true }));
            test6 = config.Bind<float>(dev, "test 6", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 120, IsAdvanced = true, Browsable = true }));
            test7 = config.Bind<float>(dev, "test 7", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 110, IsAdvanced = true, Browsable = true }));
            test8 = config.Bind<float>(dev, "test 8", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 100, IsAdvanced = true, Browsable = true }));
            test9 = config.Bind<float>(dev, "test 9", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 90, IsAdvanced = true, Browsable = true }));
            test10 = config.Bind<float>(dev, "test 10", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 80, IsAdvanced = true, Browsable = true }));
            test11 = config.Bind<float>(dev, "test 11", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 70, IsAdvanced = true, Browsable = true }));
            test12 = config.Bind<float>(dev, "test 12", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 60, IsAdvanced = true, Browsable = true }));
            test13 = config.Bind<float>(dev, "test 13", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 50, IsAdvanced = true, Browsable = true }));
            test14 = config.Bind<float>(dev, "test 14", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 40, IsAdvanced = true, Browsable = true }));
            test15 = config.Bind<float>(dev, "test 15", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 30, IsAdvanced = true, Browsable = true }));
            test16 = config.Bind<float>(dev, "test 16", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 20, IsAdvanced = true, Browsable = true }));
            test17 = config.Bind<float>(dev, "test 17", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 10, IsAdvanced = true, Browsable = true }));
            test18 = config.Bind<float>(dev, "test 18", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = 0, IsAdvanced = true, Browsable = true }));
            test19 = config.Bind<float>(dev, "test 19", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = -10, IsAdvanced = true, Browsable = true }));
            test20 = config.Bind<float>(dev, "test 20", 1f, new ConfigDescription("", new AcceptableValueRange<float>(-5000f, 5000f), new ConfigurationManagerAttributes { Order = -10, IsAdvanced = true, Browsable = true }));

            EnableAnimationFixes = config.Bind<bool>(general, "NOT IMPLEMENTED YET. De-Jank EFT Animations", true, new ConfigDescription("Attempts To Make EFT Certain Animations Less Janky, Like Inventory And Door Animations.", null, new ConfigurationManagerAttributes { Order = 430, Browsable = true }));
            OverrideCollision = config.Bind<bool>(general, "NOT IMPLEMENTED YET. Override Collision", true, new ConfigDescription("If FOV Fix is installed, will override BSG's collision system completely to make it work well with stances and alt weapon positions. If not installed, will modify BSG collision system.", null, new ConfigurationManagerAttributes { Order = 410, Browsable = true }));
            OverrideMounting = config.Bind<bool>(general, "NOT IMPLEMENTED YET. Use Realism Mounting System", true, new ConfigDescription("Overrides BSG's Mounting System WIth Realism's (That Was Implemented First). Recoil, Stance and Sway Mechanics Are All Built Around Realism's Mounting And Won't Function Correctly With BSG's.", null, new ConfigurationManagerAttributes { Order = 300, Browsable = true }));
            EnableExtraProcEffects = config.Bind<bool>(general, "Enable Extra Weapon Position/Rotation Effects", true, new ConfigDescription("Weapon Has A Slight Cant To It based On Ergo. ADS With Gasmask/Faceshield Is Canted. Weapon Cant Increases When Crouching, And Moves Closer To You. Other Sublte Effects.", null, new ConfigurationManagerAttributes { Order = 280, Browsable = true }));
            FixDeviceAlignment = config.Bind<bool>(general, "Fix Laser And Light Alignment", true, new ConfigDescription("Fixes laser and light alignment being thrown off at high FOV, and by stances. This points them along the barrel no matter the FOV or weapon rotation. Might also fix alignment issues under recoil.", null, new ConfigurationManagerAttributes { Order = 270, Browsable = true }));
            UseAnimationElbow = config.Bind<bool>(general, "Use Reload Animation Elbow", true, new ConfigDescription("During reloads and weapon manipulations, the left elbow blends over to where the animation places it, instead of the stance's elbow position. Off keeps the stance's elbow position throughout.", null, new ConfigurationManagerAttributes { Order = 265, Browsable = true }));
            EnableMountUI = config.Bind<bool>(general, "NOT IMPLEMENTED YET. Enable Mounting UI", true, new ConfigDescription("If Enabled, An Icon On Screen Will Indicate If Player Is Bracing, Mounting And What Side Of Cover They Are On.", null, new ConfigurationManagerAttributes { Order = 179, Browsable = true }));
            EnableFSAimBlock = config.Bind<bool>(general, "Enable Faceshield Aim Block", true, new ConfigDescription("Lowered Faceshields (And Other Gear Marked As Blocking ADS) Block Aiming With A Shouldered Weapon, Unless The Faceshield/Gear, Weapon Or Its Stock Allows It.", null, new ConfigurationManagerAttributes { Order = 4, Browsable = true }));
            EnableNVGAimBlock = config.Bind<bool>(general, "Enable NVG Aim Block", true, new ConfigDescription("Magnified Optics Block ADS When Using NVGs.", null, new ConfigurationManagerAttributes { Order = 5, Browsable = true }));
            EnableThermalAimBlock = config.Bind<bool>(general, "Enable Thermal Aim Block", true, new ConfigDescription("Can't Aim With Sights When Using Thermal Goggles.", null, new ConfigurationManagerAttributes { Order = 5, Browsable = true }));
            StanceSfxModifier = config.Bind<float>(general, "Stance Sfx Volume Modifier", 1f, new ConfigDescription("Gear rattle volume modifer when doing stance related things", new AcceptableValueRange<float>(0f, 3f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 153, Browsable = true }));
            AimSwayModifier = config.Bind<float>(general, "ADS Displacement Strength", 2f, new ConfigDescription("With the Alternative Aiming System on, multiplier on how much the weapon displaces or sways on ADS.", new AcceptableValueRange<float>(0f, 4f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            StanceBlendSpeed = config.Bind<float>(general, "Stance Blend Speed", 18f, new ConfigDescription("Speed of stance blending transitions", new AcceptableValueRange<float>(0.1f, 100f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 151, IsAdvanced = true, Browsable = true }));
            EnableReloadSpeedChanges = config.Bind<bool>(general, "Enable Reload Speed Changes", true, new ConfigDescription("Reload Speed Is Affected By Stance And Mounting. Recommend to disable if using Fika to avoid desync.", null, new ConfigurationManagerAttributes { Order = 180, Browsable = true }));

            EnableAltAim = config.Bind<bool>(aiming, "Enable Alternative Aiming System", true, new ConfigDescription("Sights move to camera, instead of camera to sights. This makes ADS much smoother, especially with stances.", null, new ConfigurationManagerAttributes { Order = 229, Browsable = true }));
            AdsInSpeed = config.Bind<float>(aiming, "ADS In Speed", 21f, new ConfigDescription("How quickly sights move to the camera when entering ADS with the Alternative Aiming System. Pistols use Pistol ADS In Speed.", new AcceptableValueRange<float>(0.1f, 40f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 228, IsAdvanced = false, Browsable = true }));
            AdsOutSpeed = config.Bind<float>(aiming, "ADS Out Speed", 10f, new ConfigDescription("How quickly the weapon returns from the camera when exiting ADS with the Alternative Aiming System. Pistols use Pistol ADS Out Speed.", new AcceptableValueRange<float>(0.1f, 40f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 227, IsAdvanced = false, Browsable = true }));
            PistolAdsInSpeed = config.Bind<float>(aiming, "Pistol ADS In Speed", 22f, new ConfigDescription("How quickly sights move to the camera when entering ADS with the Alternative Aiming System, for pistols.", new AcceptableValueRange<float>(0.1f, 40f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 226, IsAdvanced = false, Browsable = true }));
            PistolAdsOutSpeed = config.Bind<float>(aiming, "Pistol ADS Out Speed", 10f, new ConfigDescription("How quickly the weapon returns from the camera when exiting ADS with the Alternative Aiming System, for pistols.", new AcceptableValueRange<float>(0.1f, 40f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 225, IsAdvanced = false, Browsable = true }));

            GlobalStanceSpeed = config.Bind<float>(stanceSpeed, "Global Stance Speed", 1.85f, new ConfigDescription("Global multiplier for all stance speeds", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 150, IsAdvanced = false, Browsable = true }));
            StanceRifleDampingModifier = config.Bind<float>(stanceSpeed, "Stance Rifle Damping Modifier", 1f, new ConfigDescription("Global multiplier for all stance damping. Defines reactivness to motion, or wiggle.", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 150, IsAdvanced = true, Browsable = true }));
            StanceRifleReturnSpeedModifier = config.Bind<float>(stanceSpeed, "Stance Rifle Return Speed Modifier", 1f, new ConfigDescription("Global multiplier for all stance return speeds. Defines responsivenss and tightness of movement.", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 150, IsAdvanced = true, Browsable = true }));
            StancePistolDampingModifier = config.Bind<float>(stanceSpeed, "Stance Pistol Damping Modifier", 0.97f, new ConfigDescription("Global multiplier for all stance damping. Defines reactivness to motion, or wiggle.", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 150, IsAdvanced = true, Browsable = true }));
            StancePistolReturnSpeedModifier = config.Bind<float>(stanceSpeed, "Stance Pistol Return Speed Modifier", 1f, new ConfigDescription("Global multiplier for all stance return speeds. Defines responsivenss and tightness of movement.", new AcceptableValueRange<float>(0f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 150, IsAdvanced = true, Browsable = true }));

            EnableIdleStamDrain = config.Bind<bool>(stamina, "Enable Idle Arm Stamina Drain", true, new ConfigDescription("Arm Stamina Will Drain When Not In A Stance (High And Low Ready, Short-Stocking).", null, new ConfigurationManagerAttributes { Order = 210, Browsable = true }));
            StamDrainModi = config.Bind<float>(stamina, "Arm Stamina Drain Modifer", 1f, new ConfigDescription("Modifier for stamina drain rate as calculated by this mod. It affects stances, tac sprint, and aiming. For aiming, this mod adds its calcualted drain rate on top of the base game's ADS drain rate; this modifier only affects the former. Setting to 0 will pause regeneration instead of draining it.", new AcceptableValueRange<float>(0.0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 200, Browsable = true }));
            StamRegenRate = config.Bind<float>(stamina, "Arm Stamina Regen Rate", 2.5f, new ConfigDescription("Base regen rate used when not in a stance, but in a state that allows stamina regen (prone, mounting, inventory).", new AcceptableValueRange<float>(0.0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 200, Browsable = true }));
            EnableStanceStamChanges = config.Bind<bool>(stamina, "Enable Stance Stamina Changes", true, new ConfigDescription("Enabled Stances And Mounting To Affect Stamina And Movement Speed.", null, new ConfigurationManagerAttributes { Order = 183, Browsable = true }));

            EnableStanceMovementSpeedChanges = config.Bind<bool>(movement, "Enable Stance Movement Speed Changes", true, new ConfigDescription("Stances Modify Walk Speed And Sprint Acceleration. Does Not Affect Tactical Sprint Bonuses.", null, new ConfigurationManagerAttributes { Order = 231, Browsable = true }));
            EnableTacSprint = config.Bind<bool>(movement, "Enable Tactical Sprint Animation", true, new ConfigDescription("Enables Usage Of Tactical Sprint Animation When Sprinting From High Ready Position.", null, new ConfigurationManagerAttributes { Order = 230, Browsable = true }));
            TacSprintSpeedBonus = config.Bind<float>(movement, "Tactical Sprint Sprint Speed Bonus", 1.13f, new ConfigDescription("Sprint Speed Bonus When Sprinting From High Ready Position.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));
            TacSprintAccelBonus = config.Bind<float>(movement, "Tactical Sprint Sprint Acceleration Bonus", 1.3f, new ConfigDescription("Sprint Acceleration Bonus When Sprinting From High Ready Position.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));
            TacSprintDrainRate = config.Bind<float>(movement, "Tactical Sprint Stamina Drain Rate", 2.3f, new ConfigDescription("Stamina Drain Rate When Sprinting From High Ready Position.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));
            TacSprintWeightLimit = config.Bind<float>(movement, "Tactical Sprint Weapon Weight Limit", 5f, new ConfigDescription("Maximum Weapon Weight Allowed For Tactical Sprint. Scaled By Strength Skill.", new AcceptableValueRange<float>(4f, 8f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));
            TacSprintBullpupWeightLimit = config.Bind<float>(movement, "Tactical Sprint Bullpup Weapon Weight Limit", 6.1f, new ConfigDescription("Maximum Bullpup Weapon Weight Allowed For Tactical Sprint. Scaled By Strength Skill.", new AcceptableValueRange<float>(4f, 9f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));
            TacSprintErgoLimit = config.Bind<float>(movement, "Tactical Sprint Ergo Limit", 30f, new ConfigDescription("Minimum Weapon Ergonomics To Allow Tactical Sprint. Scaled By Strength Skill.", new AcceptableValueRange<float>(15f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 230, Browsable = true }));

            RifleOffsetX = config.Bind<float>(weapAimAndPos, "Weapon Position Offset X", -0.015f, new ConfigDescription("Adjusts The Position Of Rifle On Screen.", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            RifleOffsetY = config.Bind<float>(weapAimAndPos, "Weapon Position Offset Y", 0f, new ConfigDescription("Adjusts The Position Of Rifle On Screen.", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            RifleOffsetZ = config.Bind<float>(weapAimAndPos, "Weapon Position Offset Z", -0.0075f, new ConfigDescription("Adjusts The Position Of Rifle On Screen.", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            PistolOffsetX = config.Bind<float>(weapAimAndPos, "Pistol Position Offset X", -0.046f, new ConfigDescription("Adjusts The Pistol Position Of Pistol On Screen. Changing This Can Lead To ADS Looking Strange, Use With Caution", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            PistolOffsetY = config.Bind<float>(weapAimAndPos, "Pistol Position Offset Y", 0.0f, new ConfigDescription("Adjusts The Pistol Position Of Pistol On Screen. Changing This Can Lead To ADS Looking Strange, Use With Caution", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));
            PistolOffsetZ = config.Bind<float>(weapAimAndPos, "Pistol Position Offset Z", 0.0f, new ConfigDescription("Adjusts The Pistol Position Of Pistol On Screen. Changing This Can Lead To ADS Looking Strange, Use With Caution", null, new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 152, Browsable = true }));

            NVGIRLaserBonus = config.Bind<float>(deviceBonuses, "NVG IR Laser Bonus", 0.5f, new ConfigDescription("Hip inaccuracy multiplier when NVG is active with IR laser or visible laser.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 155, Browsable = true }));
            NVGIRLightWithLaserBonus = config.Bind<float>(deviceBonuses, "NVG IR Light With Laser Bonus", 0.4f, new ConfigDescription("Hip inaccuracy multiplier when NVG is active with IR light and laser.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 145, Browsable = true }));
            NVGIRLightBonus = config.Bind<float>(deviceBonuses, "NVG IR Light Bonus", 0.6f, new ConfigDescription("Hip inaccuracy multiplier when NVG is active with IR light only.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 140, Browsable = true }));
            NVGWhiteLightBonus = config.Bind<float>(deviceBonuses, "NVG White Light Bonus", 0.95f, new ConfigDescription("Hip inaccuracy multiplier when NVG is active with white light.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 135, Browsable = true }));
            ThermalDeviceBonus = config.Bind<float>(deviceBonuses, "Thermal Goggles Debuff", 1.15f, new ConfigDescription("Hip inaccuracy multiplier when thermal imaging is active.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 130, Browsable = true }));
            NormalVisibleLaserBonus = config.Bind<float>(deviceBonuses, "Normal Visible Laser Bonus", 0.5f, new ConfigDescription("Hip inaccuracy multiplier with visible laser in normal (non-NVG/thermal) mode.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 125, Browsable = true }));
            NormalWhiteLightWithLaserBonus = config.Bind<float>(deviceBonuses, "Normal White Light With Laser Bonus", 0.4f, new ConfigDescription("Hip inaccuracy multiplier with white light and laser in normal mode.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 120, Browsable = true }));
            NormalWhiteLightBonus = config.Bind<float>(deviceBonuses, "Normal White Light Bonus", 0.6f, new ConfigDescription("Hip inaccuracy multiplier with white light only in normal mode.", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 115, Browsable = true }));

            MeleeKeybind = config.Bind(controls, "NOT IMPLEMENTED YET. Melee Keybind", new KeyboardShortcut(KeyCode.None), new ConfigDescription("Strike With Muzzle Or Bayonet Of Equipped Weapon.", null, new ConfigurationManagerAttributes { Order = 150, Browsable = true }));
            UseMouseWheelStance = config.Bind<bool>(controls, "Enable Mouse Wheel Stance Switching", true, new ConfigDescription("Switches Between High And Low Ready Via Mouse Wheel.", null, new ConfigurationManagerAttributes { Order = 160, Browsable = true }));
            UseMouseWheelPlusKey = config.Bind<bool>(controls, "Require Key + Mouse Wheel", true, new ConfigDescription("Require Keybind + Mouse Wheel To Change Stance.", null, new ConfigurationManagerAttributes { Order = 170, Browsable = true }));
            StanceWheelComboKeyBind = config.Bind(controls, "Keybind To Use With Mouse Wheel", new KeyboardShortcut(KeyCode.LeftAlt), new ConfigDescription("Key Used In Combination With Mouse Wheel If Enabled ", null, new ConfigurationManagerAttributes { Order = 180, Browsable = true }));
            RememberStanceItem = config.Bind<bool>(controls, "Remember Stance After Using Item", true, new ConfigDescription("Remember Stance After Actions (Using Items)", null, new ConfigurationManagerAttributes { Order = 260, Browsable = true }));
            RememberStanceFiring = config.Bind<bool>(controls, "Remember Stance After Firing", true, new ConfigDescription("Remember Stance After Firing If The Player Was Aiming.", null, new ConfigurationManagerAttributes { Order = 260, Browsable = true }));
            LeanLeftTogglesLeftShoulder = config.Bind<bool>(controls, "Toggle Left Shoulder On Lean", false, new ConfigDescription("Automatically toggles left stance on lean.", null, new ConfigurationManagerAttributes { Order = 240, Browsable = true }));
            BlockFiring = config.Bind<bool>(controls, "Block Shooting While In Stance", true, new ConfigDescription("Blocks Firing While In A Stance, Will Cancel Stance If Attempting To Fire.", null, new ConfigurationManagerAttributes { Order = 250, Browsable = true }));
            FireQueueReleaseWeight = config.Bind<float>(controls, "Queued Shot Release Timing", 0.025f, new ConfigDescription("When Shooting Is Blocked By A Stance, The Queued Shot Fires Once The Stance's Animation Has Faded Below This Fraction. Lower = Later (0 = Fully Out Of The Stance, 1 = Immediately).", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 245, Browsable = true }));

            StanceSelectorKeybind = config.Bind(stanceWheel, "Stance Selection Wheel Keybind", new KeyboardShortcut(KeyCode.Mouse4), new ConfigDescription("Hold To Open The Stance Selection Wheel, Move The Mouse Towards A Stance, Release To Toggle It. Release With The Mouse In The Centre To Cancel The Current Stance. Not Available With Pistols, Or When Every Slice Is Set To None. If Active Aim Is Bound To The Same Key, The Wheel Takes It.", null, new ConfigurationManagerAttributes { Order = 70, Browsable = true }));
            StanceSelectorSensitivity = config.Bind<float>(stanceWheel, "Stance Selection Wheel Sensitivity", 3f, new ConfigDescription("How Little Mouse Movement Is Needed To Select A Stance On The Wheel. Higher = Less Movement.", new AcceptableValueRange<float>(0.05f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 60, Browsable = true }));
            WheelUpStance = config.Bind(stanceWheel, "Up Slice Stance", EWheelStance.HighReady, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 50, Browsable = true }));
            WheelUpperLeftStance = config.Bind(stanceWheel, "Upper Left Slice Stance", EWheelStance.ActiveAim, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 40, Browsable = true }));
            WheelLowerLeftStance = config.Bind(stanceWheel, "Lower Left Slice Stance", EWheelStance.None, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 35, Browsable = true }));
            WheelDownStance = config.Bind(stanceWheel, "Down Slice Stance", EWheelStance.LowReady, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 30, Browsable = true }));
            WheelUpperRightStance = config.Bind(stanceWheel, "Upper Right Slice Stance", EWheelStance.ShortStock, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 20, Browsable = true }));
            WheelLowerRightStance = config.Bind(stanceWheel, "Lower Right Slice Stance", EWheelStance.Patrol, new ConfigDescription("Stance On This Slice Of The Stance Selection Wheel. None Removes The Slice And Its Neighbours Grow Into Its Place. Applies The Next Time The Wheel Is Opened.", null, new ConfigurationManagerAttributes { Order = 10, Browsable = true }));

            ActiveAimKeybind = config.Bind(activeAim, "Active Aim Keybind", new KeyboardShortcut(KeyCode.Mouse3), new ConfigDescription("Cants The Weapon Sideways, Improving Hipfire Accuracy. Unbound By Default, Active Aim Is Also On The Stance Selection Wheel.", null, new ConfigurationManagerAttributes { Order = 110, Browsable = true }));
            ToggleActiveAim = config.Bind<bool>(activeAim, "Use Toggle For Active Aim", false, new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 109, Browsable = true }));
            ActiveAimWalkSpeedBonus = config.Bind<float>(activeAim, "Active Aim Walk Speed Modifier", 0.9f, new ConfigDescription("Multiplier applied to walk speed while in Active Aim.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 108, Browsable = true }));
            ActiveAimSprintAccelBonus = config.Bind<float>(activeAim, "Active Aim Sprint Accel Modifier", 1.1f, new ConfigDescription("Multiplier applied to sprint acceleration while in Active Aim.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 107, Browsable = true }));
            ActiveAimStaminaRate = config.Bind<float>(activeAim, "Active Aim Stamina Rate", 0.17f, new ConfigDescription("Rate at which arm stamina drains while in Active Aim.", new AcceptableValueRange<float>(0f, 10f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 106, Browsable = true }));
            ActiveAimHipfireBonus = config.Bind<float>(activeAim, "Active Aim Hipfire Bonus", 0.5f, new ConfigDescription("Multiplier applied to hipfire inaccuracy while in Active Aim.", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 105, Browsable = true }));
            ActiveAimTransitionFromIdle = config.Bind<float>(activeAim, "Active Aim Transition From: Idle", 3f, new ConfigDescription("Speed of entering Active Aim from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 105, Browsable = true }));
            ActiveAimTransitionToIdle = config.Bind<float>(activeAim, "Active Aim Transition To: Idle", 2.5f, new ConfigDescription("Speed of exiting Active Aim to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 105, Browsable = true }));
            ActiveAimBlendThresholdLowReady = config.Bind<float>(activeAim, "Active Aim Blend Threshold: Low Ready", 0.15f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 99, IsAdvanced = true, Browsable = true }));
            ActiveAimBlendThresholdHighReady = config.Bind<float>(activeAim, "Active Aim Blend Threshold: High Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 98, IsAdvanced = true, Browsable = true }));
            ActiveAimBlendThresholdLeftShoulder = config.Bind<float>(activeAim, "Active Aim Blend Threshold: Left Shoulder", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 97, IsAdvanced = true, Browsable = true }));
            ActiveAimBlendThresholdPatrol = config.Bind<float>(activeAim, "Active Aim Blend Threshold: Patrol", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 96, IsAdvanced = true, Browsable = true }));
            ActiveAimBlendThresholdShortStock = config.Bind<float>(activeAim, "Active Aim Blend Threshold: Short-Stock", 0.15f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 95, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionFromLowReady = config.Bind<float>(activeAim, "Active Aim Transition From: Low Ready", 3.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 94, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionFromHighReady = config.Bind<float>(activeAim, "Active Aim Transition From: High Ready", 2.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 93, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionFromLeftShoulder = config.Bind<float>(activeAim, "Active Aim Transition From: Left Shoulder", 3f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 92, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionFromPatrol = config.Bind<float>(activeAim, "Active Aim Transition From: Patrol", 1.85f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 91, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionFromShortStock = config.Bind<float>(activeAim, "Active Aim Transition From: Short-Stock", 2.25f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 90, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionToLowReady = config.Bind<float>(activeAim, "Active Aim Transition To Speed: Low Ready", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 89, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionToHighReady = config.Bind<float>(activeAim, "Active Aim Transition To Speed: High Ready", 0.75f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 88, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionToLeftShoulder = config.Bind<float>(activeAim, "Active Aim Transition To Speed: Left Shoulder", 0.1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 87, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionToPatrol = config.Bind<float>(activeAim, "Active Aim Transition To Speed: Patrol", 0.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 86, IsAdvanced = true, Browsable = true }));
            ActiveAimTransitionToShortStock = config.Bind<float>(activeAim, "Active Aim Transition To Speed: Short-Stock", 0.2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 85, IsAdvanced = true, Browsable = true }));
            ActiveAimSpeedModifier = config.Bind<float>(activeAim, "Active Aim Speed Modifier", 0.95f, new ConfigDescription("Multiplier applied to all stance transition speeds while in Active Aim.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 84, IsAdvanced = true, Browsable = true }));
            ActiveAimMagazineReloadSpeedModifier = config.Bind<float>(activeAim, "Active Aim Magazine Reload Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to magazine reload speed while in Active Aim.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 83, IsAdvanced = true, Browsable = true }));
            ActiveAimWeaponManipSpeedModifier = config.Bind<float>(activeAim, "Active Aim Chamber Reload Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to chamber check, rechamber, malf fix speed while in Active Aim.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 82, IsAdvanced = true, Browsable = true }));
            ActiveAimPumpBoltSpeedModifier = config.Bind<float>(activeAim, "Active Aim Pump Action Speed Modifier", 1.2f, new ConfigDescription("Multiplier applied to pump action speed while in Active Aim.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 81, IsAdvanced = true, Browsable = true }));

            HighReadyKeybind = config.Bind(highReady, "High Ready Keybind", new KeyboardShortcut(KeyCode.UpArrow), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 75, Browsable = true }));
            HighReadyWalkSpeedBonus = config.Bind<float>(highReady, "High Ready Walk Speed Modifier", 1.035f, new ConfigDescription("Multiplier applied to walk speed while in High Ready.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 74, Browsable = true }));
            HighReadySprintAccelBonus = config.Bind<float>(highReady, "High Ready Sprint Accel Modifier", 1.2f, new ConfigDescription("Multiplier applied to sprint acceleration while in High Ready.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 73, Browsable = true }));
            HighReadyStaminaRate = config.Bind<float>(highReady, "High Ready Stamina Rate", 1.6f, new ConfigDescription("Rate at which arm stamina regenerates while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 72, Browsable = true }));
            HighReadyTransitionFromIdle = config.Bind<float>(highReady, "High Ready Transition From: Idle", 3f, new ConfigDescription("Speed of entering High Ready from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 71, Browsable = true }));
            HighReadyTransitionToIdle = config.Bind<float>(highReady, "High Ready Transition To: Idle", 2.65f, new ConfigDescription("Speed of exiting High Ready to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 70, Browsable = true }));
            HighReadyBlendThresholdActiveAim = config.Bind<float>(highReady, "High Ready Blend Threshold: Active Aim", 0.1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 64, IsAdvanced = true, Browsable = true }));
            HighReadyBlendThresholdLowReady = config.Bind<float>(highReady, "High Ready Blend Threshold: Low Ready", 0.0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 63, IsAdvanced = true, Browsable = true }));
            HighReadyBlendThresholdLeftShoulder = config.Bind<float>(highReady, "High Ready Blend Threshold: Left Shoulder", 0.0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 62, IsAdvanced = true, Browsable = true }));
            HighReadyBlendThresholdPatrol = config.Bind<float>(highReady, "High Ready Blend Threshold: Patrol", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 61, IsAdvanced = true, Browsable = true }));
            HighReadyBlendThresholdShortStock = config.Bind<float>(highReady, "High Ready Blend Threshold: Short-Stock", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 60, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionFromActiveAim = config.Bind<float>(highReady, "High Ready Transition From: Active Aim", 3.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 59, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionFromLowReady = config.Bind<float>(highReady, "High Ready Transition From: Low Ready", 2.75f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 58, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionFromLeftShoulder = config.Bind<float>(highReady, "High Ready Transition From: Left Shoulder", 1.95f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 57, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionFromPatrol = config.Bind<float>(highReady, "High Ready Transition From: Patrol", 1.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 56, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionFromShortStock = config.Bind<float>(highReady, "High Ready Transition From: Short-Stock", 2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 55, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionToActiveAim = config.Bind<float>(highReady, "High Ready Transition To Speed: Active Aim", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 54, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionToLowReady = config.Bind<float>(highReady, "High Ready Transition To Speed: Low Ready", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 53, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionToLeftShoulder = config.Bind<float>(highReady, "High Ready Transition To Speed: Left Shoulder", 0.55f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 52, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionToPatrol = config.Bind<float>(highReady, "High Ready Transition To Speed: Patrol", 1.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 51, IsAdvanced = true, Browsable = true }));
            HighReadyTransitionToShortStock = config.Bind<float>(highReady, "High Ready Transition To Speed: Short-Stock", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 50, IsAdvanced = true, Browsable = true }));
            HighReadySpeedModifier = config.Bind<float>(highReady, "High Ready Speed Modifier", 0.87f, new ConfigDescription("Multiplier applied to all stance transition speeds while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 49, IsAdvanced = true, Browsable = true }));
            HighReadyMagazineReloadSpeedModifier = config.Bind<float>(highReady, "High Ready Magazine Reload Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to magazine reload speed while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 48, IsAdvanced = true, Browsable = true }));
            HighReadyWeaponManipSpeedModifier = config.Bind<float>(highReady, "High Ready Weapon Manipulation Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to chamber check, rechamber, malf fix speed while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 47, IsAdvanced = true, Browsable = true }));
            HighReadyTubeReloadSpeedModifier = config.Bind<float>(highReady, "High Ready Tube Reload Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to tube reload speed while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 46, IsAdvanced = true, Browsable = true }));
            HighReadyTopReloadSpeedModifier = config.Bind<float>(highReady, "High Ready Top Reload Speed Modifier", 1.15f, new ConfigDescription("Multiplier applied to top reload speed while in High Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 45, IsAdvanced = true, Browsable = true }));

            LowReadyKeybind = config.Bind(lowReady, "Low Ready Keybind", new KeyboardShortcut(KeyCode.DownArrow), new ConfigDescription("", null, new ConfigurationManagerAttributes { Order = 40, Browsable = true }));
            LowReadyWalkSpeedBonus = config.Bind<float>(lowReady, "Low Ready Walk Speed Modifier", 1.05f, new ConfigDescription("Multiplier applied to walk speed while in Low Ready.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 39, Browsable = true }));
            LowReadySprintAccelBonus = config.Bind<float>(lowReady, "Low Ready Sprint Accel Modifier", 1.25f, new ConfigDescription("Multiplier applied to sprint acceleration while in Low Ready.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 38, Browsable = true }));
            LowReadyStaminaRate = config.Bind<float>(lowReady, "Low Ready Stamina Rate", 2.2f, new ConfigDescription("Rate at which arm stamina regenerates while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 37, Browsable = true }));
            LowReadyTransitionFromIdle = config.Bind<float>(lowReady, "Low Ready Transition From: Idle", 2.5f, new ConfigDescription("Speed of entering Low Ready from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 36, Browsable = true }));
            LowReadyTransitionToIdle = config.Bind<float>(lowReady, "Low Ready Transition To: Idle", 2.6f, new ConfigDescription("Speed of exiting Low Ready to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 35, Browsable = true }));
            LowReadyBlendThresholdActiveAim = config.Bind<float>(lowReady, "Low Ready Blend Threshold: Active Aim", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 34, IsAdvanced = true, Browsable = true }));
            LowReadyBlendThresholdHighReady = config.Bind<float>(lowReady, "Low Ready Blend Threshold: High Ready", 0.15f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 33, IsAdvanced = true, Browsable = true }));
            LowReadyBlendThresholdLeftShoulder = config.Bind<float>(lowReady, "Low Ready Blend Threshold: Left Shoulder", 0.25f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 32, IsAdvanced = true, Browsable = true }));
            LowReadyBlendThresholdPatrol = config.Bind<float>(lowReady, "Low Ready Blend Threshold: Patrol", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 31, IsAdvanced = true, Browsable = true }));
            LowReadyBlendThresholdShortStock = config.Bind<float>(lowReady, "Low Ready Blend Threshold: Short-Stock", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 30, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionFromActiveAim = config.Bind<float>(lowReady, "Low Ready Transition From: Active Aim", 2.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 29, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionFromHighReady = config.Bind<float>(lowReady, "Low Ready Transition From: High Ready", 2.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 28, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionFromLeftShoulder = config.Bind<float>(lowReady, "Low Ready Transition From: Left Shoulder", 1.8f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 27, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionFromPatrol = config.Bind<float>(lowReady, "Low Ready Transition From: Patrol", 1.8f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 26, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionFromShortStock = config.Bind<float>(lowReady, "Low Ready Transition From: Short-Stock", 1.7f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 25, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionToActiveAim = config.Bind<float>(lowReady, "Low Ready Transition To Speed: Active Aim", 2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 24, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionToHighReady = config.Bind<float>(lowReady, "Low Ready Transition To Speed: High Ready", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 23, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionToLeftShoulder = config.Bind<float>(lowReady, "Low Ready Transition To Speed: Left Shoulder", 0.2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 22, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionToPatrol = config.Bind<float>(lowReady, "Low Ready Transition To Speed: Patrol", 0.15f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 21, IsAdvanced = true, Browsable = true }));
            LowReadyTransitionToShortStock = config.Bind<float>(lowReady, "Low Ready Transition To Speed: Short-Stock", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 20, IsAdvanced = true, Browsable = true }));
            LowReadySpeedModifier = config.Bind<float>(lowReady, "Low Ready Speed Modifier", 1.0f, new ConfigDescription("Multiplier applied to all stance transition speeds while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 19, IsAdvanced = true, Browsable = true }));
            LowReadyMagazineReloadSpeedModifier = config.Bind<float>(lowReady, "Low Ready Magazine Reload Speed Modifier", 0.95f, new ConfigDescription("Multiplier applied to magazine reload speed while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 18, IsAdvanced = true, Browsable = true }));
            LowReadyWeaponManipSpeedModifier = config.Bind<float>(lowReady, "Low Ready Chamber Reload Speed Modifier", 0.98f, new ConfigDescription("Multiplier applied to chamber check, rechamber, malf fix speed while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 17, IsAdvanced = true, Browsable = true }));
            LowReadyTubeReloadSpeedModifier = config.Bind<float>(lowReady, "Low Ready Tube Reload Speed Modifier", 0.95f, new ConfigDescription("Multiplier applied to tube reload speed while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 16, IsAdvanced = true, Browsable = true }));
            LowReadyTopReloadSpeedModifier = config.Bind<float>(lowReady, "Low Ready Top Reload Speed Modifier", 1.08f, new ConfigDescription("Multiplier applied to top reload speed while in Low Ready.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 15, IsAdvanced = true, Browsable = true }));

            ShortStockKeybind = config.Bind(shortStock, "Short-Stock Keybind", new KeyboardShortcut(KeyCode.Mouse3, [KeyCode.LeftControl]), new ConfigDescription("Tucks The Weapon's Stock Under Player's Arm, Shortening The Overall Length Of The Wweapon To Prevent Muzzle Being Pushed Away From Target.", null, new ConfigurationManagerAttributes { Order = 10, Browsable = true }));
            ShortStockWalkSpeedBonus = config.Bind<float>(shortStock, "Short-Stock Walk Speed Modifier", 0.9f, new ConfigDescription("Multiplier applied to walk speed while Short-Stocking.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 9, Browsable = true }));
            ShortStockSprintAccelBonus = config.Bind<float>(shortStock, "Short-Stock Sprint Accel Modifier", 0.9f, new ConfigDescription("Multiplier applied to sprint acceleration while Short-Stocking.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 8, Browsable = true }));
            ShortStockStaminaRate = config.Bind<float>(shortStock, "Short-Stock Stamina Rate", 1.1f, new ConfigDescription("Rate at which arm stamina regenerates while Short-Stocking.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 7, Browsable = true }));
            ShortStockHipfireBonus = config.Bind<float>(shortStock, "Short-Stock Hipfire Bonus", 1.35f, new ConfigDescription("Multiplier applied to hipfire accuracy while Short-Stocking.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 6, Browsable = true }));
            ShortStockTransitionFromIdle = config.Bind<float>(shortStock, "Short-Stock Transition From: Idle", 1.7f, new ConfigDescription("Speed of entering Short-Stock from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 6, Browsable = true }));
            ShortStockTransitionToIdle = config.Bind<float>(shortStock, "Short-Stock Transition To: Idle", 1.8f, new ConfigDescription("Speed of exiting Short-Stock to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 5, Browsable = true }));
            ShortStockBlendThresholdActiveAim = config.Bind<float>(shortStock, "Short-Stock Blend Threshold: Active Aim", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 2, IsAdvanced = true, Browsable = true }));
            ShortStockBlendThresholdHighReady = config.Bind<float>(shortStock, "Short-Stock Blend Threshold: High Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 1, IsAdvanced = true, Browsable = true }));
            ShortStockBlendThresholdLowReady = config.Bind<float>(shortStock, "Short-Stock Blend Threshold: Low Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 0, IsAdvanced = true, Browsable = true }));
            ShortStockBlendThresholdPatrol = config.Bind<float>(shortStock, "Short-Stock Blend Threshold: Patrol", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -1, IsAdvanced = true, Browsable = true }));
            ShortStockBlendThresholdLeftShoulder = config.Bind<float>(shortStock, "Short-Stock Blend Threshold: Left Shoulder", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -2, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionFromActiveAim = config.Bind<float>(shortStock, "Short-Stock Transition From: Active Aim", 1.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -3, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionFromHighReady = config.Bind<float>(shortStock, "Short-Stock Transition From: High Ready", 1.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -4, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionFromLowReady = config.Bind<float>(shortStock, "Short-Stock Transition From: Low Ready", 1.75f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -5, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionFromPatrol = config.Bind<float>(shortStock, "Short-Stock Transition From: Patrol", 1.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -6, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionFromLeftShoulder = config.Bind<float>(shortStock, "Short-Stock Transition From: Left Shoulder", 1.55f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -7, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionToActiveAim = config.Bind<float>(shortStock, "Short-Stock Transition To Speed: Active Aim", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -8, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionToHighReady = config.Bind<float>(shortStock, "Short-Stock Transition To Speed: High Ready", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -9, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionToLowReady = config.Bind<float>(shortStock, "Short-Stock Transition To Speed: Low Ready", 0.8f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -10, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionToPatrol = config.Bind<float>(shortStock, "Short-Stock Transition To Speed: Patrol", 0.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -11, IsAdvanced = true, Browsable = true }));
            ShortStockTransitionToLeftShoulder = config.Bind<float>(shortStock, "Short-Stock Transition To Speed: Left Shoulder", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -12, IsAdvanced = true, Browsable = true }));
            ShortStockSpeedModifier = config.Bind<float>(shortStock, "Short-Stock Speed Modifier", 0.93f, new ConfigDescription("Multiplier applied to all stance transition speeds while Short-Stocking.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -13, IsAdvanced = true, Browsable = true }));
            ShortStockPumpBoltSpeedModifier = config.Bind<float>(shortStock, "Short-Stock Pump Action Speed Modifier", 0.9f, new ConfigDescription("Multiplier applied to pump action speed while Short-Stocking.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = -14, IsAdvanced = true, Browsable = true }));

            PatrolKeybind = config.Bind(patrol, "Patrol/Neutral Stance Keybind", new KeyboardShortcut(KeyCode.Mouse3, [KeyCode.LeftAlt]), new ConfigDescription("Puts The Weapon In A Neutral Position, Improving Arm Stam Regen And Walk Speed. For Maximum Larping.", null, new ConfigurationManagerAttributes { Order = 55, Browsable = true }));
            PatrolWalkSpeedBonus = config.Bind<float>(patrol, "Patrol Walk Speed Modifier", 1.12f, new ConfigDescription("Multiplier applied to walk speed while in Patrol stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 54, Browsable = true }));
            PatrolSprintAccelBonus = config.Bind<float>(patrol, "Patrol Sprint Accel Modifier", 1.45f, new ConfigDescription("Multiplier applied to sprint acceleration while in Patrol stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 53, Browsable = true }));
            PatrolStaminaRate = config.Bind<float>(patrol, "Patrol Stamina Rate", 3.0f, new ConfigDescription("Rate at which arm stamina regenerates while in Patrol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 52, Browsable = true }));
            PatrolSearchSpeedBonus = config.Bind<float>(patrol, "Patrol Search Speed Bonus", 0.25f, new ConfigDescription("When in Patrol stance, givces a loot speed and search speed buff. 0.25 = 1.25x speed", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 52, Browsable = true }));
            PatrolTransitionFromIdle = config.Bind<float>(patrol, "Patrol Transition From: Idle", 1.7f, new ConfigDescription("Speed of entering Patrol stance from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 51, Browsable = true }));
            PatrolTransitionToIdle = config.Bind<float>(patrol, "Patrol Transition To: Idle", 2f, new ConfigDescription("Speed of exiting Patrol stance to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 50, Browsable = true }));
            PatrolBlendThresholdActiveAim = config.Bind<float>(patrol, "Patrol Blend Threshold: Active Aim", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 45, IsAdvanced = true, Browsable = true }));
            PatrolBlendThresholdHighReady = config.Bind<float>(patrol, "Patrol Blend Threshold: High Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 44, IsAdvanced = true, Browsable = true }));
            PatrolBlendThresholdLowReady = config.Bind<float>(patrol, "Patrol Blend Threshold: Low Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 43, IsAdvanced = true, Browsable = true }));
            PatrolBlendThresholdLeftShoulder = config.Bind<float>(patrol, "Patrol Blend Threshold: Left Shoulder", 0.1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 42, IsAdvanced = true, Browsable = true }));
            PatrolBlendThresholdShortStock = config.Bind<float>(patrol, "Patrol Blend Threshold: Short-Stock", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 41, IsAdvanced = true, Browsable = true }));
            PatrolBlendThresholdPistol = config.Bind<float>(patrol, "Patrol Blend Threshold: Pistol", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 41, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromActiveAim = config.Bind<float>(patrol, "Patrol Transition From: Active Aim", 1.65f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 40, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromPistol = config.Bind<float>(patrol, "Patrol Transition From: Pistol", 1.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 40, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromHighReady = config.Bind<float>(patrol, "Patrol Transition From: High Ready", 1.7f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 39, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromLowReady = config.Bind<float>(patrol, "Patrol Transition From: Low Ready", 1.85f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 38, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromLeftShoulder = config.Bind<float>(patrol, "Patrol Transition From: Left Shoulder", 1.65f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 37, IsAdvanced = true, Browsable = true }));
            PatrolTransitionFromShortStock = config.Bind<float>(patrol, "Patrol Transition From: Short-Stock", 1.65f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 36, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToActiveAim = config.Bind<float>(patrol, "Patrol Transition To Speed: Active Aim", 1.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 35, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToPistol = config.Bind<float>(patrol, "Patrol Transition To Speed: Pistol", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 35, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToHighReady = config.Bind<float>(patrol, "Patrol Transition To Speed: High Ready", 1.6f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 34, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToLowReady = config.Bind<float>(patrol, "Patrol Transition To Speed: Low Ready", 0.5f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 33, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToLeftShoulder = config.Bind<float>(patrol, "Patrol Transition To Speed: Left Shoulder", 1.275f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 32, IsAdvanced = true, Browsable = true }));
            PatrolTransitionToShortStock = config.Bind<float>(patrol, "Patrol Transition To Speed: Short-Stock", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 31, IsAdvanced = true, Browsable = true }));
            PatrolSpeedModifier = config.Bind<float>(patrol, "Patrol Speed Modifier", 0.88f, new ConfigDescription("Multiplier applied to all stance transition speeds while in Patrol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 30, IsAdvanced = true, Browsable = true }));

            LeftShoulderWalkSpeedBonus = config.Bind<float>(leftShoulder, "Left Shoulder Walk Speed Modifier", 0.88f, new ConfigDescription("Multiplier applied to walk speed while in Left Shoulder stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 35, Browsable = true }));
            LeftShoulderSprintAccelBonus = config.Bind<float>(leftShoulder, "Left Shoulder Sprint Accel Modifier", 0.9f, new ConfigDescription("Multiplier applied to sprint acceleration while in Left Shoulder stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 34, Browsable = true }));
            LeftShoulderStaminaRate = config.Bind<float>(leftShoulder, "Left Shoulder Stamina Rate", 0.25f, new ConfigDescription("Rate at which arm stamina changes while in Left Shoulder stance.", new AcceptableValueRange<float>(0f, 10f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 33, Browsable = true }));
            LeftShoulderHipfireBonus = config.Bind<float>(leftShoulder, "Left Shoulder Hipfire Bonus", 1.35f, new ConfigDescription("Multiplier applied to hipfire accuracy while in Left Shoulder stance.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 32, Browsable = true }));
            LeftShoulderTransitionFromIdle = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: Idle", 2f, new ConfigDescription("Speed of entering Left Shoulder from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 32, Browsable = true }));
            LeftShoulderTransitionToIdle = config.Bind<float>(leftShoulder, "Left Shoulder Transition To: Idle", 2f, new ConfigDescription("Speed of exiting Left Shoulder to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 31, Browsable = true }));
            LeftShoulderBlendThresholdActiveAim = config.Bind<float>(leftShoulder, "Left Shoulder Blend Threshold: Active Aim", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 29, IsAdvanced = true, Browsable = true }));
            LeftShoulderBlendThresholdHighReady = config.Bind<float>(leftShoulder, "Left Shoulder Blend Threshold: High Ready", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 28, IsAdvanced = true, Browsable = true }));
            LeftShoulderBlendThresholdLowReady = config.Bind<float>(leftShoulder, "Left Shoulder Blend Threshold: Low Ready", 0.0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 27, IsAdvanced = true, Browsable = true }));
            LeftShoulderBlendThresholdPatrol = config.Bind<float>(leftShoulder, "Left Shoulder Blend Threshold: Patrol", 0.05f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 26, IsAdvanced = true, Browsable = true }));
            LeftShoulderBlendThresholdShortStock = config.Bind<float>(leftShoulder, "Left Shoulder Blend Threshold: Short-Stock", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 25, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionFromActiveAim = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: Active Aim", 2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 24, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionFromHighReady = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: High Ready", 1.95f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 23, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionFromLowReady = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: Low Ready", 2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 22, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionFromPatrol = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: Patrol", 1.2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 21, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionFromShortStock = config.Bind<float>(leftShoulder, "Left Shoulder Transition From: Short-Stock", 1.7f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 20, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionToActiveAim = config.Bind<float>(leftShoulder, "Left Shoulder Transition To Speed: Active Aim", 1f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 19, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionToHighReady = config.Bind<float>(leftShoulder, "Left Shoulder Transition To Speed: High Ready", 0.2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 18, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionToLowReady = config.Bind<float>(leftShoulder, "Left Shoulder Transition To Speed: Low Ready", 2f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 17, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionToPatrol = config.Bind<float>(leftShoulder, "Left Shoulder Transition To Speed: Patrol", 0.975f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 16, IsAdvanced = true, Browsable = true }));
            LeftShoulderTransitionToShortStock = config.Bind<float>(leftShoulder, "Left Shoulder Transition To Speed: Short-Stock", 0.9f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 15, IsAdvanced = true, Browsable = true }));
            LeftShoulderSpeedModifier = config.Bind<float>(leftShoulder, "Left Shoulder Speed Modifier", 0.85f, new ConfigDescription("Multiplier applied to all stance transition speeds while in Left Shoulder stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 14, IsAdvanced = true, Browsable = true }));
            LeftShoulderPumpBoltSpeedModifier = config.Bind<float>(leftShoulder, "Left Shoulder Pump Action Speed Modifier", 0.85f, new ConfigDescription("Multiplier applied to pump action speed while in Left Shoulder stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 13, IsAdvanced = true, Browsable = true }));

            PistolSpeedModifier = config.Bind<float>(pistol, "Pistol Speed Modifier", 1.1f, new ConfigDescription("Multiplier applied to all stance transition speeds while using a pistol.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 14, IsAdvanced = true, Browsable = true }));
            PistolWalkSpeedBonus = config.Bind<float>(pistol, "Pistol Enter Walk Speed Modifier", 1.04f, new ConfigDescription("Multiplier applied to walk speed when in pistol stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 10, Browsable = true }));
            PistolSprintAccelBonus = config.Bind<float>(pistol, "Pistol Enter Sprint Accel Modifier", 1.25f, new ConfigDescription("Multiplier applied to sprint acceleration when in pistol stance.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 9, Browsable = true }));
            PistolStaminaRate = config.Bind<float>(pistol, "Pistol Stamina Rate", 3f, new ConfigDescription("Rate at which arm stamina regenerates while in pistol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 8, Browsable = true }));
            PistolHipfireBonus = config.Bind<float>(pistol, "Pistol Enter Hipfire Bonus", 0.8f, new ConfigDescription("Multiplier applied to hipfire accuracy when in pistol stance.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 11, Browsable = true }));
            PistolPatrolBlendModifier = config.Bind<float>(pistol, "Pistol Blend Threshold: Patrol Stance", 0f, new ConfigDescription("", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 13, Browsable = true }));
            PistolTransitionFromIdle = config.Bind<float>(pistol, "Pistol Transition From: Idle", 2.85f, new ConfigDescription("Speed of entering pistol stance from idle (no previous stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 13, Browsable = true }));
            PistolTransitionFromPatrol = config.Bind<float>(pistol, "Pistol Transition From: Patrol Stance", 1.5f, new ConfigDescription("Speed of entering pistol stance from Patrol Stance.", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 13, Browsable = true }));
            PistolTransitionToIdle = config.Bind<float>(pistol, "Pistol Transition To: Idle", 3f, new ConfigDescription("Speed of exiting pistol stance to idle (no next stance).", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 12, Browsable = true }));
            PistolTransitionToPatrol = config.Bind<float>(pistol, "Pistol Transition To: Patrol Stance", 1f, new ConfigDescription("Speed of exiting pistol stance to Patrol Stance.", new AcceptableValueRange<float>(0f, 50f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 12, Browsable = true }));
            PistolMagazineReloadSpeedModifier = config.Bind<float>(pistol, "Pistol Magazine Reload Speed Modifier", 1f, new ConfigDescription("Multiplier applied to magazine reload speed while in pistol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 7, IsAdvanced = true, Browsable = true }));
            PistolRevolverReloadSpeedModifier = config.Bind<float>(pistol, "Pistol Revolver Reload Speed Modifier", 1.1f, new ConfigDescription("Multiplier applied to revolver reload speed while in pistol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 6, IsAdvanced = true, Browsable = true }));
            PistolWeaponManipSpeedModifier = config.Bind<float>(pistol, "Pistol Chamber Reload Speed Modifier", 1.1f, new ConfigDescription("Multiplier applied to chamber reload speed while in pistol stance.", new AcceptableValueRange<float>(0f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 5, IsAdvanced = true, Browsable = true }));

            EnableWeaponRetention = config.Bind<bool>(retention, "Enable Weapon Retention", true, new ConfigDescription("Quick Drawing The Pistol (Double Tap) Keeps The Primary Weapon In Your Left Hand.", null, new ConfigurationManagerAttributes { Order = 60, Browsable = true }));
            RetentionMaxWeight = config.Bind<float>(retention, "Max Weight", 6f, new ConfigDescription("Heavier Weapons Use The Normal Quick Draw. This Is The Effective Weight In KG: Weapon Weight Reduced By Ergonomics And Strength.", new AcceptableValueRange<float>(1f, 20f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 50, Browsable = true }));
            RetentionSpeed = config.Bind<float>(retention, "Transition Speed", 2.7f, new ConfigDescription("How Fast The Primary Weapon Moves To And From The Left Hand. Heavier Weapons Are Slower. Global Stance Speed And The Stance Rifle Damping And Return Speed Modifiers Also Apply.", new AcceptableValueRange<float>(0.1f, 10f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 45, Browsable = true }));
            RetentionAimSway = config.Bind<float>(retention, "One-Handed Aim Sway", 1f, new ConfigDescription("Extra Sway And Breathing When Aiming The Pistol With One Hand. 0 = None, 1 = Twice As Much. More With Heavier Pistols, Reduced By The Higher Of Pistol Or Revolver Skill.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 44, Browsable = true }));
            RetentionRecoil = config.Bind<float>(retention, "One-Handed Recoil", 0.25f, new ConfigDescription("Extra Recoil When Firing The Pistol With One Hand. 0 = None, 1 = Twice As Much. Reduced By The Higher Of Pistol Or Revolver Skill.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 43, Browsable = true }));
            PistolDrawSpeed = config.Bind<float>(retention, "Pistol Draw Speed Modifier", 0.8f, new ConfigDescription("Multiplier applied to the speed of drawing the pistol normally. Heavier pistols are slower (effective weight). Boosted by the higher of Pistol or Revolver Skill. Quick draws aren't affected. 1 = no change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 43, Browsable = true }));
            QuickDrawSpeed = config.Bind<float>(retention, "Pistol Quick Draw Speed", 1f, new ConfigDescription("Animation speed when quick drawing the pistol (double tap). Heavier pistols are slower (effective weight). Boosted by the higher of Pistol or Revolver Skill. 1.5 is the Base Game Modifier.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 42, Browsable = true }));
            RetentionQuickDrawSpeed = config.Bind<float>(retention, "Retention Quick Draw Speed Modifier", 1.2f, new ConfigDescription("Multiplier Applied To The Pistol's Quick Draw Speed When The Primary Weapon Stays In Your Left Hand. 1 = No Change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 41, Browsable = true }));
            RetentionSprintPosition = config.Bind<Vector3>(retention, "Sprint Carry Position", new Vector3(-0.02f, -0.26f, 0.28f), new ConfigDescription("Left Hand Position While Sprinting With The Weapon, In Metres From The Left Shoulder. X = Right, Y = Up, Z = Forward.", null, new ConfigurationManagerAttributes { Order = 20, IsAdvanced = true, Browsable = true }));
            RetentionSprintRotation = config.Bind<Vector3>(retention, "Sprint Carry Rotation", new Vector3(-45f, 15f, 10f), new ConfigDescription("Weapon Rotation While Sprinting With It. X = Muzzle Down, Y = Muzzle Right, Z = Tilt Left.", null, new ConfigurationManagerAttributes { Order = 10, IsAdvanced = true, Browsable = true }));
            PistolRetentionWalkSpeed = config.Bind<float>(retention, "Pistol Retention Walk Speed Modifier", 0.9f, new ConfigDescription("Multiplier Applied To Walk Speed While The Primary Weapon Is Held In The Left Hand. Heavier Weapons Slow You Down More (Effective Weight, As In Max Weight). Replaces The Normal Pistol Stance Modifier. 1 = No Change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 4, Browsable = true }));
            PistolRetentionSprintSpeed = config.Bind<float>(retention, "Pistol Retention Sprint Speed Modifier", 0.88f, new ConfigDescription("Multiplier Applied To Sprint Speed While The Primary Weapon Is Held In The Left Hand. Heavier Weapons Slow You Down More (Effective Weight, As In Max Weight). 1 = No Change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 3, Browsable = true }));
            PistolRetentionSprintAccel = config.Bind<float>(retention, "Pistol Retention Sprint Accel Modifier", 0.81f, new ConfigDescription("Multiplier Applied To Sprint Acceleration While The Primary Weapon Is Held In The Left Hand. Heavier Weapons Slow You Down More (Effective Weight, As In Max Weight). Replaces The Normal Pistol Stance Modifier. 1 = No Change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 2, Browsable = true }));
            PistolRetentionHipfire = config.Bind<float>(retention, "Pistol Retention Hipfire Modifier", 1.5f, new ConfigDescription("Multiplier Applied To Hipfire Inaccuracy While The Primary Weapon Is Held In The Left Hand. Worse With Heavier Pistols, Reduced By The Higher Of Pistol Or Revolver Skill. Replaces The Normal Pistol Stance Bonus. 1 = No Change, Higher = Less Accurate.", new AcceptableValueRange<float>(0f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 1, Browsable = true }));
            PistolRetentionAimSpeed = config.Bind<float>(retention, "Pistol Retention Aim Speed Modifier", 0.55f, new ConfigDescription("Multiplier Applied To The Speed Of Aiming In While The Primary Weapon Is Held In The Left Hand, With And Without The Alternative Aiming System. Slower With Heavier Pistols, Reduced By The Higher Of Pistol Or Revolver Skill. 1 = No Change.", new AcceptableValueRange<float>(0.1f, 5f), new ConfigurationManagerAttributes { ShowRangeAsPercent = false, Order = 0, Browsable = true }));

        }
    }
}
