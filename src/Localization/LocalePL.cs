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
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Wyburzanie" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Tryb domyślny" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Jak buldożer przejmuje prywatne budynki, gdy nie przytrzymujesz klawisza drugiego trybu.\n\n**Wartość rynkowa**: zapłać właścicielom tyle, ile warta jest nieruchomość.\n\n**Wywłaszczenie**: zapłać niewielką stałą opłatę, ale rozgniewaj całe miasto." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Przytrzymaj, aby użyć drugiego trybu" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Przytrzymaj ten klawisz podczas wyburzania, aby użyć trybu innego niż domyślny." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Przytrzymaj, aby użyć drugiego trybu" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Cena według wartości rynkowej" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Skaluje koszt trybu Wartość rynkowa. Przy 100% płacisz roczny czynsz pomnożony przez poziom budynku." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Opłata za wywłaszczenie" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "Stała opłata za każdy wywłaszczony budynek, niezależnie od jego wartości." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Spadek zadowolenia za wywłaszczenie" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Ile zadowolenia traci całe miasto za każdy wywłaszczony budynek. Łączny spadek nigdy nie przekracza 20 i zmniejsza się o połowę z każdym miesiącem w grze." },
                { Setting.kAngerFactorLocaleID, "Stosowanie wywłaszczeń" },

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
