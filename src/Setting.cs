using Colossal.IO.AssetDatabase;
using Game.Input;
using Game.Modding;
using Game.Settings;

namespace ImminentDomain
{
    // The mod's page in the options menu.
    [FileLocation(nameof(ImminentDomain))]
    [SettingsUIKeyboardAction(kSwapModeAction)]
    public class Setting : ModSetting
    {
        // The options menu tab every setting is on.
        public const string kTabGeneral = "General";

        // The settings that choose how the bulldozer behaves.
        public const string kSectionBulldozing = "Bulldozing";

        // Names the input action that is held to use the other mode.
        public const string kSwapModeAction = "SwapMode";

        // Fair Market has no lasting effect on the city, so it is the safer mode to start with.
        public const BulldozeMode kDefaultMode = BulldozeMode.FairMarket;

        // Creates the settings with their shipped defaults.
        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // Restores every setting except key bindings to its shipped default.
        public override void SetDefaults()
        {
            DefaultMode = kDefaultMode;
        }

        // The mode the bulldozer uses while the swap key is not held.
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public BulldozeMode DefaultMode { get; set; }

        // Held while bulldozing to use the mode that is not the default.
        [SettingsUIKeyboardBinding(BindingKeyboard.N, kSwapModeAction)]
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public ProxyBinding SwapModeKey { get; set; }
    }
}
