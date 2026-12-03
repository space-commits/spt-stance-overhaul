using RealismCommonLib.Keybinds;

namespace StanceOverhaul.SubSystem.StanceInput
{
    // Registered once for the whole session, EFT's input runs in and out of raid
    internal static class StanceKeybinds
    {
        public static ModKeybind Patrol = null!;
        public static ModKeybind LowReady = null!;
        public static ModKeybind HighReady = null!;
        public static ModKeybind ShortStock = null!;
        public static ModKeybind Melee = null!;
        // Hold in both modes, the listener makes the toggle from the held state
        public static ModKeybind ActiveAim = null!;
        public static ModKeybind Selector = null!;

        public static void Register()
        {
            Patrol = ModKeybinds.Register(PluginConfig.PatrolKeybind, EModBindType.Press);
            LowReady = ModKeybinds.Register(PluginConfig.LowReadyKeybind, EModBindType.Press);
            HighReady = ModKeybinds.Register(PluginConfig.HighReadyKeybind, EModBindType.Press);
            ShortStock = ModKeybinds.Register(PluginConfig.ShortStockKeybind, EModBindType.Press);
            Melee = ModKeybinds.Register(PluginConfig.MeleeKeybind, EModBindType.Press);
            ActiveAim = ModKeybinds.Register(PluginConfig.ActiveAimKeybind, EModBindType.Hold);
            Selector = ModKeybinds.Register(PluginConfig.StanceSelectorKeybind, EModBindType.Hold);
        }
    }
}
