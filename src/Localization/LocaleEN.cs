using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for en-US.
    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        // Lists every text id with its translation.
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Imminent Domain" },
                { m_Setting.GetBindingMapLocaleID(), "Imminent Domain" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "General" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Gameplay" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Default" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Controls" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Fair Market" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Imminent Domain" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Debug" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Enable Mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Enabled**: the mod sets what bulldozing private buildings costs, and how the city reacts.\n\n**Disabled**: bulldozing works the same as in the base game." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Default Mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "How the city takes private buildings, by bulldozing them or building over them, when you are not holding the Swap Mode key.\n\n**Fair Market**: pay the owners what the property is worth.\n\n**Imminent Domain**: pay a fraction of what the property is worth, but upset the whole city." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Swap Mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Hold this key while bulldozing, or while building over private buildings, to use the other mode." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Swap Bulldozing Mode" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Cap Penalty" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Enabled**: the city never loses more happiness from Imminent Domain than the Max Penalty.\n\n**Disabled**: the happiness loss has no limit." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Max Penalty" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "The most happiness the whole city can lose from Imminent Domain at once." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Price Scale" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Scales what you pay owners to take their buildings without upsetting the city.\n\nAt 100%, you pay one year of rent. Above 100%, the whole city also gains happiness for each building you buy." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Citizen Happiness Bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "How much happiness the whole city gains for each building you buy with a Price Scale above 100%." },
                { Setting.kGoodwillFactorLocaleID, "Renowned parks or generous land offers" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Bonus Decay Speed" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "How quickly the happiness gained from generous offers wears off.\n\nAt 100%, it halves with each in-game month.\nAt 25%, it lasts four times as long.\nAt 200%, it wears off twice as fast." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Cap Bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Enabled**: the city never gains more happiness from generous offers than the Max Bonus.\n\n**Disabled**: the happiness gain has no limit." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Max Bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "The most happiness the whole city can gain from generous offers at once." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Price Scale" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "What you pay for each building you take with Imminent Domain, as a percentage of one year of rent.\n\nThe Fair Market Price Scale does not affect it." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Citizen Happiness Penalty" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "How much happiness the whole city loses for each building you take with Imminent Domain." },
                { Setting.kAngerFactorLocaleID, "Lack of renowned parks or use of Imminent Domain" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Penalty Decay Speed" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "How quickly the happiness lost to Imminent Domain wears off.\n\nAt 100%, it halves with each in-game month.\nAt 25%, it lasts four times as long.\nAt 200%, it wears off twice as fast." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Show Price Breakdown" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Enabled**: while bulldozing at Fair Market price, the cursor also shows how the price is worked out, so you can see what makes a building expensive.\n\n**Disabled**: only the price is shown." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Yearly Rent: {YEARLY_RENT}\nPrice Scale: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "The installed version of the mod.\n\nInclude it when you report a bug." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Release Channel" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Fair Market" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Imminent Domain" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
