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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Gameplay" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Predefinito" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Comandi" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Valore di mercato" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Esproprio" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Debug" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Attiva mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Attivata**: la mod decide quanto costa demolire gli edifici privati e come reagisce la città.\n\n**Disattivata**: la demolizione funziona come nel gioco base." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modalità predefinita" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Come acquisisci gli edifici privati, demolendoli o costruendoci sopra, quando non tieni premuto il tasto Cambia modalità.\n\n**Valore di mercato**: paga ai proprietari quanto vale l'immobile.\n\n**Esproprio**: paga una frazione di quanto vale l'immobile, ma scontenta l'intera città." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Cambia modalità" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Tieni premuto questo tasto durante la demolizione, o mentre costruisci sopra edifici privati, per usare l'altra modalità." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Cambia modalità di demolizione" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Limita penalità" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Attivata**: la città non perde mai per gli espropri più felicità della penalità massima.\n\n**Disattivata**: la perdita di felicità non ha limiti." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Penalità massima" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "La felicità massima che tutta la città può perdere per gli espropri in un dato momento." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Scala del prezzo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Regola quanto paghi ai proprietari per prendere i loro edifici senza scontentare la città.\n\nAl 100%, paghi un anno di affitto. Oltre il 100%, tutta la città guadagna anche felicità per ogni edificio che compri." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Bonus di felicità dei cittadini" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Quanta felicità guadagna tutta la città per ogni edificio che compri con una scala del prezzo superiore al 100%." },
                { Setting.kGoodwillFactorLocaleID, "Parchi rinomati o offerte generose per i terreni" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Velocità di attenuazione del bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Quanto rapidamente svanisce la felicità guadagnata con le offerte generose.\n\nAl 100%, si dimezza a ogni mese di gioco.\nAl 25%, dura quattro volte di più.\nAl 200%, svanisce due volte più in fretta." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Limita bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Attivata**: la città non guadagna mai con le offerte generose più felicità del bonus massimo.\n\n**Disattivata**: l'aumento di felicità non ha limiti." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Bonus massimo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "La felicità massima che tutta la città può guadagnare con le offerte generose in un dato momento." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Scala del prezzo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Quanto paghi per ogni edificio che espropri, come percentuale di un anno di affitto.\n\nLa scala del prezzo del valore di mercato non ha effetto su di esso." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalità di felicità dei cittadini" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Quanta felicità perde tutta la città per ogni edificio che espropri." },
                { Setting.kAngerFactorLocaleID, "Mancanza di parchi rinomati o ricorso agli espropri" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Velocità di attenuazione della penalità" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Quanto rapidamente svanisce la perdita di felicità causata dagli espropri.\n\nAl 100%, si dimezza a ogni mese di gioco.\nAl 25%, dura quattro volte di più.\nAl 200%, svanisce due volte più in fretta." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Mostra dettaglio del prezzo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Attivata**: quando demolisci a valore di mercato, il cursore mostra anche come viene calcolato il prezzo, così puoi vedere cosa rende costoso un edificio.\n\n**Disattivata**: viene mostrato solo il prezzo." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Affitto annuo: {YEARLY_RENT}\nScala del prezzo: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versione" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "La versione installata della mod.\n\nIndicala quando segnali un bug." },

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
