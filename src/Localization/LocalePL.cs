using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for pl-PL.
    public class LocalePL : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocalePL(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Ogólne" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Rozgrywka" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Domyślny" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Sterowanie" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Wartość rynkowa" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Wywłaszczenie" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Wyszukiwanie błędów" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Włącz mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Włączony**: mod ustala koszt wyburzania prywatnych budynków i reakcję miasta.\n\n**Wyłączony**: wyburzanie działa jak w podstawowej grze." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Tryb domyślny" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Jak miasto przejmuje prywatne budynki, wyburzając je lub budując na ich miejscu, gdy nie przytrzymujesz klawisza Zmień tryb.\n\n**Wartość rynkowa**: zapłać właścicielom tyle, ile warta jest nieruchomość.\n\n**Wywłaszczenie**: zapłać ułamek wartości nieruchomości, ale rozgniewaj całe miasto." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Zmień tryb" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Przytrzymaj ten klawisz podczas wyburzania lub budowania na miejscu prywatnych budynków, aby użyć drugiego trybu." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Zmień tryb wyburzania" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Ogranicz karę" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Włączone**: miasto nigdy nie traci przez wywłaszczenia więcej zadowolenia, niż wynosi maksymalna kara.\n\n**Wyłączone**: spadek zadowolenia nie ma limitu." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Maksymalna kara" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Największy spadek zadowolenia, jaki całe miasto może naraz ponieść przez wywłaszczenia." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Skala ceny" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Skaluje kwotę, którą płacisz właścicielom za przejęcie ich budynków bez gniewu miasta.\n\nPrzy 100% płacisz roczny czynsz. Powyżej 100% całe miasto zyskuje też zadowolenie za każdy kupiony budynek." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Premia do zadowolenia mieszkańców" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Ile zadowolenia zyskuje całe miasto za każdy budynek kupiony przy skali ceny powyżej 100%." },
                { Setting.kGoodwillFactorLocaleID, "Renomowane parki lub hojne oferty za grunty" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Tempo wygasania premii" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Jak szybko wygasa zadowolenie zyskane dzięki hojnym ofertom.\n\nPrzy 100% zmniejsza się o połowę z każdym miesiącem w grze.\nPrzy 25% trwa cztery razy dłużej.\nPrzy 200% wygasa dwa razy szybciej." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Ogranicz premię" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Włączone**: miasto nigdy nie zyskuje dzięki hojnym ofertom więcej zadowolenia, niż wynosi maksymalna premia.\n\n**Wyłączone**: wzrost zadowolenia nie ma limitu." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Maksymalna premia" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Największy wzrost zadowolenia, jaki całe miasto może naraz zyskać dzięki hojnym ofertom." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Skala ceny" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Ile płacisz za każdy wywłaszczony budynek, jako procent rocznego czynszu.\n\nSkala ceny wartości rynkowej nie ma na to wpływu." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Spadek zadowolenia mieszkańców" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Ile zadowolenia traci całe miasto za każdy wywłaszczony budynek." },
                { Setting.kAngerFactorLocaleID, "Brak renomowanych parków lub stosowanie wywłaszczeń" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Tempo wygasania kary" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Jak szybko wygasa spadek zadowolenia spowodowany wywłaszczeniami.\n\nPrzy 100% zmniejsza się o połowę z każdym miesiącem w grze.\nPrzy 25% trwa cztery razy dłużej.\nPrzy 200% wygasa dwa razy szybciej." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Pokaż rozbicie ceny" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Włączone**: podczas wyburzania po wartości rynkowej kursor pokazuje też, jak obliczana jest cena, aby było widać, co podnosi cenę budynku.\n\n**Wyłączone**: wyświetlana jest tylko cena." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Czynsz roczny: {YEARLY_RENT}\nSkala ceny: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Wersja" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "Zainstalowana wersja moda.\n\nDołącz tę informację podczas zgłaszania błędu." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Kanał wydania" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Wartość rynkowa" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Wywłaszczenie" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
