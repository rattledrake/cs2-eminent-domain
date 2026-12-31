using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for de-DE.
    public class LocaleDE : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleDE(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Allgemein" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Planieren" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Standardmodus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Wie die Planierraupe private Gebäude übernimmt, solange du die Taste für den anderen Modus nicht hältst.\n\n**Marktwert**: Du zahlst den Eigentümern, was das Grundstück wert ist.\n\n**Enteignung**: Du zahlst eine kleine Pauschale, verärgerst aber die ganze Stadt." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Für anderen Modus halten" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Halte diese Taste beim Planieren, um den Modus zu verwenden, der nicht dein Standard ist." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Für anderen Modus halten" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Preis bei Marktwert" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Skaliert die Kosten für den Modus „Marktwert“. Bei 100 % zahlst du eine Jahresmiete multipliziert mit der Gebäudestufe." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Gebühr bei Enteignung" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "Die Pauschale für jedes Gebäude, das du enteignest, unabhängig von seinem Wert." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Zufriedenheitsverlust bei Enteignung" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Wie viel Zufriedenheit die ganze Stadt für jedes enteignete Gebäude verliert. Der Gesamtverlust steigt nie über 20 und halbiert sich mit jedem Monat im Spiel." },
                { Setting.kAngerFactorLocaleID, "Einsatz von Enteignungen" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "Die installierte Version des Mods.\n\nGib diese an, wenn du einen Fehlerbericht einreichst." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Release-Kanal" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Marktwert" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Enteignung" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
