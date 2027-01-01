using System;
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
    [SettingsUIGroupOrder(kSectionDefault, kSectionControls, kSectionFairMarket, kSectionImminentDomain, kSectionDebug)]
    [SettingsUIShowGroupName(kSectionControls, kSectionFairMarket, kSectionImminentDomain, kSectionDebug)]
    public class Setting : ModSetting
    {
        private int m_FairMarketPricePercent;
        private int m_ImminentDomainPricePercent;

        public const string kTabGeneral = "General";
        public const string kTabGameplay = "Gameplay";

        public const string kSectionDefault = "Default";
        public const string kSectionControls = "Controls";
        public const string kSectionFairMarket = "Fair Market";
        public const string kSectionImminentDomain = "Imminent Domain";
        public const string kSectionDebug = "DebugSection";

        // Names the input action that is held to use the other mode.
        public const string kSwapModeAction = "SwapMode";

        // The game's own text for low park pride, which Imminent Domain shares with any future use by the game.
        public const string kAngerFactorLocaleID = "Common.HAPPINESS_FACTOR_NEGATIVE[ParkPride]";

        // The game's own text for high park pride, which generous offers now share with renowned parks.
        public const string kGoodwillFactorLocaleID = "Common.HAPPINESS_FACTOR_POSITIVE[ParkPride]";

        // On, so the mod works as soon as it is installed.
        public const bool kDefaultEnableMod = true;

        // Fair Market has no lasting effect on the city, so it is the safer mode to start with.
        public const BulldozeMode kDefaultMode = BulldozeMode.FairMarket;

        // Off, since most players only need the price itself.
        public const bool kDefaultShowPriceBreakdown = false;

        // Charges exactly what the property is valued at.
        public const int kDefaultFairMarketPricePercent = 100;

        // The lowest Price Scale, so a fair offer never pays owners less than the property is worth.
        public const int kMinFairMarketPricePercent = 100;

        // The highest Price Scale.
        public const int kMaxFairMarketPricePercent = 300;

        // Half the default penalty, so paying extra is a gentler lever than taking.
        public const int kDefaultGenerousOfferBonus = 2;

        // Capped, so overpaying can't keep the city happy for good.
        public const bool kDefaultCapGenerousOfferBonus = true;

        // The same as the default maximum penalty.
        public const int kDefaultGenerousOfferBonusCap = 20;

        // Halves each in-game month, so the city soon forgets.
        public const int kDefaultGenerousOfferBonusDecaySpeed = 100;

        // A tenth of what the property is worth, so taking stays far cheaper than buying.
        public const int kDefaultImminentDomainPricePercent = 10;

        // The lowest Imminent Domain price scale, which takes buildings for free.
        public const int kMinImminentDomainPricePercent = 0;

        // The highest Imminent Domain price scale, so taking always costs less than buying.
        public const int kMaxImminentDomainPricePercent = 99;

        // Noticeable for one building, and a crisis after about five in quick succession.
        public const int kDefaultImminentDomainPenalty = 4;

        // Capped, so a burst of takings can't sink the city's happiness for good.
        public const bool kDefaultCapImminentDomainPenalty = true;

        // Enough for about five buildings at the default penalty.
        public const int kDefaultImminentDomainPenaltyCap = 20;

        // Halves each in-game month, so the city forgives in time.
        public const int kDefaultImminentDomainPenaltyDecaySpeed = 100;

        // Creates the settings with their shipped defaults.
        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // Restores every setting except key bindings to its shipped default.
        public override void SetDefaults()
        {
            EnableMod = kDefaultEnableMod;
            DefaultMode = kDefaultMode;
            ShowPriceBreakdown = kDefaultShowPriceBreakdown;
            FairMarketPricePercent = kDefaultFairMarketPricePercent;
            GenerousOfferBonus = kDefaultGenerousOfferBonus;
            GenerousOfferBonusDecaySpeed = kDefaultGenerousOfferBonusDecaySpeed;
            CapGenerousOfferBonus = kDefaultCapGenerousOfferBonus;
            GenerousOfferBonusCap = kDefaultGenerousOfferBonusCap;
            ImminentDomainPricePercent = kDefaultImminentDomainPricePercent;
            ImminentDomainPenalty = kDefaultImminentDomainPenalty;
            ImminentDomainPenaltyDecaySpeed = kDefaultImminentDomainPenaltyDecaySpeed;
            CapImminentDomainPenalty = kDefaultCapImminentDomainPenalty;
            ImminentDomainPenaltyCap = kDefaultImminentDomainPenaltyCap;
        }

        [SettingsUISection(kTabGeneral, kSectionDefault)]
        public bool EnableMod { get; set; }

        // The mode used for private buildings while the swap key is not held.
        [SettingsUISection(kTabGeneral, kSectionControls)]
        public BulldozeMode DefaultMode { get; set; }

        // Held while bulldozing or building over private buildings to use the mode that is not the default.
        [SettingsUIKeyboardBinding(BindingKeyboard.N, kSwapModeAction)]
        [SettingsUISection(kTabGeneral, kSectionControls)]
        public ProxyBinding SwapModeKey { get; set; }

        // Whether bulldozing at Fair Market price also shows how the price is worked out.
        [SettingsUISection(kTabGeneral, kSectionDebug)]
        public bool ShowPriceBreakdown { get; set; }

        // Read-only, so players can confirm which build they're on when reporting issues.
        [SettingsUISection(kTabGeneral, kSectionDebug)]
        public string ModVersion => Mod.Version;

        // Read-only, so players can tell a shipped Release build apart from a Debug one.
        [SettingsUISection(kTabGeneral, kSectionDebug)]
        public string ReleaseChannel =>
#if DEBUG
            "Debug";
#else
            "Release";
#endif

        // Scales the Fair Market price of every building.
        [SettingsUISlider(min = kMinFairMarketPricePercent, max = kMaxFairMarketPricePercent, step = 5, unit = Unit.kPercentage)]
        [SettingsUISection(kTabGameplay, kSectionFairMarket)]
        public int FairMarketPricePercent
        {
            get => m_FairMarketPricePercent;

            /*
                Settings saved by older versions can hold values outside the slider's range,
                and the game loads them as they are.
            */
            set => m_FairMarketPricePercent = Math.Max(kMinFairMarketPricePercent, Math.Min(kMaxFairMarketPricePercent, value));
        }

        // Happiness points the whole city gains for each building bought with a Price Scale above 100%.
        [SettingsUISlider(min = 0, max = 10, step = 1, unit = Unit.kInteger)]
        [SettingsUISection(kTabGameplay, kSectionFairMarket)]
        public int GenerousOfferBonus { get; set; }

        // How quickly the happiness gained from generous offers wears off, from 4x slower to 2x faster than normal.
        [SettingsUISlider(min = 25, max = 200, step = 25, unit = Unit.kPercentage)]
        [SettingsUISection(kTabGameplay, kSectionFairMarket)]
        public int GenerousOfferBonusDecaySpeed { get; set; }

        // Whether the city's total happiness gain from generous offers is held at a maximum.
        [SettingsUISection(kTabGameplay, kSectionFairMarket)]
        public bool CapGenerousOfferBonus { get; set; }

        // The most happiness the city can gain from generous offers while the cap is on.
        [SettingsUISlider(min = 0, max = 100, step = 5, unit = Unit.kInteger)]
        [SettingsUISection(kTabGameplay, kSectionFairMarket)]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(CapGenerousOfferBonus), true)]
        public int GenerousOfferBonusCap { get; set; }

        // What Imminent Domain costs for each building, as a percentage of its unscaled Fair Market price.
        [SettingsUISlider(min = kMinImminentDomainPricePercent, max = kMaxImminentDomainPricePercent, step = 1, unit = Unit.kPercentage)]
        [SettingsUISection(kTabGameplay, kSectionImminentDomain)]
        public int ImminentDomainPricePercent
        {
            get => m_ImminentDomainPricePercent;
            set => m_ImminentDomainPricePercent = Math.Max(kMinImminentDomainPricePercent, Math.Min(kMaxImminentDomainPricePercent, value));
        }

        // Happiness points the whole city loses for each building taken with Imminent Domain.
        [SettingsUISlider(min = 0, max = 10, step = 1, unit = Unit.kInteger)]
        [SettingsUISection(kTabGameplay, kSectionImminentDomain)]
        public int ImminentDomainPenalty { get; set; }

        // How quickly the happiness lost to Imminent Domain wears off, from 4x slower to 2x faster than normal.
        [SettingsUISlider(min = 25, max = 200, step = 25, unit = Unit.kPercentage)]
        [SettingsUISection(kTabGameplay, kSectionImminentDomain)]
        public int ImminentDomainPenaltyDecaySpeed { get; set; }

        // Whether the city's total happiness loss from Imminent Domain is held at a maximum.
        [SettingsUISection(kTabGameplay, kSectionImminentDomain)]
        public bool CapImminentDomainPenalty { get; set; }

        // The most happiness the city can lose from Imminent Domain while the cap is on.
        [SettingsUISlider(min = 0, max = 100, step = 5, unit = Unit.kInteger)]
        [SettingsUISection(kTabGameplay, kSectionImminentDomain)]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(CapImminentDomainPenalty), true)]
        public int ImminentDomainPenaltyCap { get; set; }
    }
}
