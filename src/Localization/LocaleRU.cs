using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for ru-RU.
    public class LocaleRU : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleRU(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Общее" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Снос" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Режим по умолчанию" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Как бульдозер изымает частные здания, если не удерживать клавишу другого режима.\n\n**Рыночная цена**: заплатите владельцам столько, сколько стоит недвижимость.\n\n**Принудительное изъятие**: заплатите небольшую фиксированную сумму, но вызовите недовольство всего города." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Удерживать для другого режима" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Удерживайте эту клавишу при сносе, чтобы использовать режим, отличный от выбранного по умолчанию." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Удерживать для другого режима" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Цена по рыночной стоимости" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Изменяет стоимость в режиме «Рыночная цена». При 100% вы платите годовую арендную плату, умноженную на уровень здания." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Плата за принудительное изъятие" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "Фиксированная плата за каждое изъятое здание независимо от его стоимости." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Потеря довольства при изъятии" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Сколько довольства теряет весь город за каждое изъятое здание. Общая потеря не превышает 20 и уменьшается вдвое с каждым игровым месяцем." },
                { Setting.kAngerFactorLocaleID, "Применение принудительного изъятия" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Версия" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "Установленная версия мода.\n\nУкажите её при подаче отчёта об ошибке." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Канал выпуска" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Рыночная цена" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Принудительное изъятие" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
