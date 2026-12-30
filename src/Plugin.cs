using BepInEx;
using StanceOverhaul.Controllers;
using StanceOverhaul.Patches;
using EFT;
using Unity;
using UnityEngine;
using static RealismCommonLib.Plugin;
using RootMotion.FinalIK;
using StanceOverhaul.Events;
using StanceOverhaul.Integration;
using RealismCommonLib.Integration;

namespace StanceOverhaul
{
    [BepInDependency(RealismCommonLib.Plugin.MOD_GUID, "1.1.0")]
    [BepInPlugin(MOD_GUID, MOD_NAME, MOD_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static StanceController StanceControllerInstance;

        public const string MOD_GUID = "com.fontaine.spt-stance-overhaul";
        public const string MOD_NAME = "Fontaine-SPTStanceOverhaul";
        public const string MOD_VERSION = "0.3.0";

        void Awake()
        {
            PluginConfig.InitConfigBindings(Config);
            SubSystem.StanceInput.StanceKeybinds.Register();

            ModuleServices.Register<IStanceInfo>(new StanceInfoProvider());

            ItemStats.FaceShieldAdsAttributes.Register();

            SubscribeToEvents();

            EnablePatches();
        }

        void EnablePatches()
        {
            //Spring
            new ZeroAdjustmentsPatch().Enable();
            new SpringResetPatch().Enable();
            new SpringGetPatch().Enable();
            new SpringUpdatePatch().Enable();

            //Animation
            new SetFireModePatch().Enable();
            new InitTransformsPatch().Enable();
            new ShouldMoveWeapCloserPatch().Enable();
            new HandIKPatch().Enable();
            new ElbowIKPatch().Enable();
            new PropSoundPatch().Enable();
            new PreRecoilPosePatch().Enable();
            new PostRecoilPosePatch().Enable();            new AfterRecoilOffsetPatch().Enable();
            new EquipRecoilPatch().Enable();
            new UpdateCurrentScopeRotationPatch().Enable();

            //State & Stats
            new UpdateWeaponVariablesPatch().Enable();
            new UpdateHipInaccuracyPatch().Enable();
            new CalculateCameraPositionPatch().Enable();
            new OperateStationaryWeaponPatch().Enable();
            new CameraDeltaTimePatch().Enable();
            new PatrolLootSpeedPatch().Enable();
            new WeaponOverlappingPatch().Enable();
            new ResetCanUsePropStatePatch().Enable();
            new SetInteractInHandsPatch().Enable();

            if (PluginConfig.FixDeviceAlignment.Value)
                new LaserBeamFovShearPatch().Enable();

            new AimLegStaminaSpillPatch().Enable();

            //Weapon retention
            new WeaponRemoveStartPatch().Enable();
            new WeaponSpawnStartPatch().Enable();
            new CompassRetentionPatch().Enable();
            new FovSquashPatch().Enable();

            //Input
            new SelectionWheelAxesPatch().Enable();

            //new TacticalReloadPatch().Enable();
            /*            new SprintPatch().Enable();
                        new DisableAimOnReloadPatch().Enable();*/
            /*            new ChangeScopePatch().Enable();*/
            /*        new MountingAndCollisionPatch().Enable();
                    new CollisionPatch().Enable();*/

            /*            new WeaponOverlapViewPatch().Enable();
                        new WeaponOverlappingPatch().Enable();*/
            /*            new ShouldMoveWeapCloserPatch().Enable();*/
            /*       new WeaponLengthPatch().Enable();*/
            /*      new InitTransformsPatch().Enable();*/
            /*       new ChangePosePatch().Enable();
                   new SetTiltPatch().Enable();*/

            //new ProcessEffectorsPatch().Enable();

            //new SpringGetRelativePatch().Enable();

            /*            new ShiftWeaponRootPatch().Enable();
                        new HeadPatch().Enable();*/

            //new ApplyComplexRotationPatch().Enable();


            //new CameraPatch().Enable();
            /*
                        new CalibrateLocalPatch().Enable();
                        new CalibratePatch().Enable();
            */

            //new BlenderPatch().Enable();


            /*            new ScopeRotationPatch().Enable();



                        new ApplyAimingAlignmentPatch().Enable();*/


            //new ApplyPositionPatch().Enable();

            //new TacticalReloadMethodPatch().Enable();
            /*           new FOVPatch().Enable();
                       new IsAimingPatch().Enable();
                       new IsAimingPatch1().Enable();
                       new IsAimingPatch2().Enable();
                       new IsAimingPatch3().Enable();
                       new IsAimingPatch4().Enable();
                       new IsAimingPatch5().Enable();
                       new CamRecoilPatch().Enable();
                       new IntensityByAimingPatch().Enable();
                       new UpdateAimWeightPatch().Enable();*/
        }

        void SubscribeToEvents()
        {
            RealismCommonLib.Events.PlayerEvents.OnPlayerInitRef += AddStanceComponentsToPlayer;

            if (PluginConfig.FixDeviceAlignment.Value)
                Application.onBeforeRender += WeaponLightFovShear.OnBeforeRender;
        }

        void AddStanceComponentsToPlayer(Player player)
        {
            player.gameObject.AddComponent<StanceController>();

            StanceEvents.RaiseOnPlayerLoad(player);
        }
    }
}



