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
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Bulldozing" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Default mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "How the bulldozer takes private buildings unless you hold the other mode key.\n\n**Fair Market**: pay the owners what the property is worth.\n\n**Imminent Domain**: pay a small flat fee, but upset the whole city." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Hold for other mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Hold this key while bulldozing to use the mode that is not your default." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Hold for other mode" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Fair Market price" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Scales what Fair Market costs. At 100%, you pay one year of rent multiplied by the building level." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Imminent Domain fee" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "The flat fee for each building you take with Imminent Domain, whatever it is worth." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Imminent Domain happiness penalty" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "How much happiness the whole city loses for each building you take with Imminent Domain. The total never goes above 20, and halves with each in-game month that passes." },
                { Setting.kAngerFactorLocaleID, "Use of imminent domain" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "The installed version of the mod.\n\nInclude this when filing a bug report." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Release channel" },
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
