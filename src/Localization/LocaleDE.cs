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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Gameplay" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Standard" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Steuerung" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Marktwert" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Enteignung" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Debug" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Mod aktivieren" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Aktiviert**: Der Mod legt fest, was das Planieren privater Gebäude kostet und wie die Stadt darauf reagiert.\n\n**Deaktiviert**: Das Planieren funktioniert wie im Basisspiel." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Standardmodus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Wie die Stadt private Gebäude durch Planieren oder Überbauen übernimmt, solange du die Taste „Modus wechseln“ nicht hältst.\n\n**Marktwert**: Du zahlst den Eigentümern, was das Grundstück wert ist.\n\n**Enteignung**: Du zahlst nur einen Bruchteil dessen, was das Grundstück wert ist, verärgerst aber die ganze Stadt." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Modus wechseln" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Halte diese Taste beim Planieren oder beim Überbauen privater Gebäude, um den anderen Modus zu verwenden." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Planiermodus wechseln" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Verlust begrenzen" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Aktiviert**: Die Stadt verliert durch Enteignung nie mehr Zufriedenheit als der maximale Verlust erlaubt.\n\n**Deaktiviert**: Der Zufriedenheitsverlust hat keine Grenze." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Maximaler Verlust" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Wie viel Zufriedenheit die ganze Stadt durch Enteignung höchstens auf einmal verlieren kann." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Preisfaktor" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Skaliert, was du den Eigentümern zahlst, um ihre Gebäude zu übernehmen, ohne die Stadt zu verärgern.\n\nBei 100 % zahlst du eine Jahresmiete. Über 100 % gewinnt die ganze Stadt außerdem für jedes Gebäude, das du kaufst, an Zufriedenheit." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Zufriedenheitsbonus der Bürger" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Wie viel Zufriedenheit die ganze Stadt für jedes Gebäude gewinnt, das du mit einem Preisfaktor über 100 % kaufst." },
                { Setting.kGoodwillFactorLocaleID, "Berühmte Parks oder großzügige Kaufangebote" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Abklinggeschwindigkeit des Bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Wie schnell die durch großzügige Angebote gewonnene Zufriedenheit nachlässt.\n\nBei 100 % halbiert sie sich mit jedem Monat im Spiel.\nBei 25 % hält sie viermal so lange an.\nBei 200 % lässt sie doppelt so schnell nach." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Bonus begrenzen" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Aktiviert**: Die Stadt gewinnt durch großzügige Angebote nie mehr Zufriedenheit als der maximale Bonus erlaubt.\n\n**Deaktiviert**: Der Zufriedenheitsgewinn hat keine Grenze." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Maximaler Bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Wie viel Zufriedenheit die ganze Stadt durch großzügige Angebote höchstens auf einmal gewinnen kann." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Preisfaktor" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Was du für jedes Gebäude zahlst, das du enteignest, als Prozentsatz einer Jahresmiete.\n\nDer Preisfaktor für den Marktwert wirkt sich nicht darauf aus." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Zufriedenheitsverlust der Bürger" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Wie viel Zufriedenheit die ganze Stadt für jedes enteignete Gebäude verliert." },
                { Setting.kAngerFactorLocaleID, "Mangel an berühmten Parks oder Einsatz von Enteignungen" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Abklinggeschwindigkeit des Verlusts" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Wie schnell der Zufriedenheitsverlust durch Enteignung nachlässt.\n\nBei 100 % halbiert er sich mit jedem Monat im Spiel.\nBei 25 % hält er viermal so lange an.\nBei 200 % lässt er doppelt so schnell nach." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Preisaufschlüsselung anzeigen" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Aktiviert**: Beim Planieren zum Marktwert zeigt der Cursor zusätzlich, wie sich der Preis ergibt, damit du siehst, was ein Gebäude teuer macht.\n\n**Deaktiviert**: Nur der Preis wird angezeigt." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Jahresmiete: {YEARLY_RENT}\nPreisfaktor: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "Die installierte Version des Mods.\n\nGib sie an, wenn du einen Fehler meldest." },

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
