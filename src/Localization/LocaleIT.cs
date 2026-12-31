using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for it-IT.
    public class LocaleIT : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleIT(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Generale" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Demolizione" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modalità predefinita" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Come vengono acquisiti gli edifici privati da demolire se non tieni premuto il tasto dell'altra modalità.\n\n**Valore di mercato**: paga ai proprietari quanto vale l'immobile.\n\n**Esproprio**: paga una piccola tariffa fissa, ma scontenta l'intera città." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Tieni premuto per l'altra modalità" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Tieni premuto questo tasto durante la demolizione per usare la modalità non predefinita." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Tieni premuto per l'altra modalità" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Prezzo al valore di mercato" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Regola il costo della modalità Valore di mercato. Al 100%, paghi un anno di affitto moltiplicato per il livello dell'edificio." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Tariffa di esproprio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "La tariffa fissa per ogni edificio espropriato, qualunque sia il suo valore." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalità di felicità per esproprio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Quanta felicità perde tutta la città per ogni edificio espropriato. Il totale non supera mai 20 e si dimezza a ogni mese di gioco." },
                { Setting.kAngerFactorLocaleID, "Ricorso agli espropri" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versione" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "La versione installata della mod.\n\nIncludi questa informazione quando segnali un bug." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Canale di rilascio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Valore di mercato" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Esproprio" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
