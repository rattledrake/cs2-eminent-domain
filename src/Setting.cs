using Colossal.IO.AssetDatabase;
using Game.Input;
using Game.Modding;
using Game.Settings;
using Game.UI;

namespace ImminentDomain
{
    // The mod's page in the options menu.
    [FileLocation(nameof(ImminentDomain))]
    [SettingsUIKeyboardAction(kSwapModeAction)]
    [SettingsUIGroupOrder(kSectionBulldozing, kSectionVersion)]
    public class Setting : ModSetting
    {
        // The options menu tab every setting is on.
        public const string kTabGeneral = "General";

        // The settings that choose how the bulldozer behaves.
        public const string kSectionBulldozing = "Bulldozing";

        // The read-only build details players include in bug reports.
        public const string kSectionVersion = "Version";

        // Names the input action that is held to use the other mode.
        public const string kSwapModeAction = "SwapMode";

        // The game's own text for low park pride, which only happens because of this mod.
        public const string kAngerFactorLocaleID = "Common.HAPPINESS_FACTOR_NEGATIVE[ParkPride]";

        // Fair Market has no lasting effect on the city, so it is the safer mode to start with.
        public const BulldozeMode kDefaultMode = BulldozeMode.FairMarket;

        // Charges exactly what the property is valued at.
        public const int kDefaultFairMarketPricePercent = 100;

        // Cheap next to the fair market price of most buildings.
        public const int kDefaultImminentDomainFee = 10000;

        // Noticeable for one building, and a crisis after about five in quick succession.
        public const int kDefaultImminentDomainPenalty = 4;

        // Creates the settings with their shipped defaults.
        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // Restores every setting except key bindings to its shipped default.
        public override void SetDefaults()
        {
            DefaultMode = kDefaultMode;
            FairMarketPricePercent = kDefaultFairMarketPricePercent;
            ImminentDomainFee = kDefaultImminentDomainFee;
            ImminentDomainPenalty = kDefaultImminentDomainPenalty;
        }

        // The mode the bulldozer uses while the swap key is not held.
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public BulldozeMode DefaultMode { get; set; }

        // Held while bulldozing to use the mode that is not the default.
        [SettingsUIKeyboardBinding(BindingKeyboard.N, kSwapModeAction)]
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public ProxyBinding SwapModeKey { get; set; }

        // Scales the Fair Market price of every building.
        [SettingsUISlider(min = 5, max = 200, step = 5, unit = Unit.kPercentage)]
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public int FairMarketPricePercent { get; set; }

        // What Imminent Domain costs for each building, whatever it is worth.
        [SettingsUISlider(min = 0, max = 100000, step = 1000, unit = Unit.kMoney)]
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public int ImminentDomainFee { get; set; }

        // Happiness points the whole city loses for each building taken with Imminent Domain.
        [SettingsUISlider(min = 0, max = 10, step = 1, unit = Unit.kInteger)]
        [SettingsUISection(kTabGeneral, kSectionBulldozing)]
        public int ImminentDomainPenalty { get; set; }

        // Read-only, so players can confirm which build they're on when reporting issues.
        [SettingsUISection(kTabGeneral, kSectionVersion)]
        public string ModVersion => Mod.Version;

        // Read-only, so players can tell a shipped Release build apart from a Debug one.
        [SettingsUISection(kTabGeneral, kSectionVersion)]
        public string ReleaseChannel =>
#if DEBUG
            "Debug";
#else
            "Release";
#endif
    }
}
