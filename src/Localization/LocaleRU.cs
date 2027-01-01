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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Игровой процесс" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "По умолчанию" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Управление" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Рыночная цена" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Принудительное изъятие" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Отладка" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Включить мод" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Включено**: мод определяет, сколько стоит снос частных зданий и как на него реагирует город.\n\n**Выключено**: снос работает как в базовой игре." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Режим по умолчанию" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Как город изымает частные здания при сносе или строительстве поверх них, если не удерживать клавишу «Сменить режим».\n\n**Рыночная цена**: заплатите владельцам столько, сколько стоит недвижимость.\n\n**Принудительное изъятие**: заплатите лишь часть стоимости недвижимости, но вызовите недовольство всего города." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Сменить режим" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Удерживайте эту клавишу при сносе или строительстве поверх частных зданий, чтобы использовать другой режим." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Сменить режим сноса" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Ограничить штраф" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Включено**: город никогда не теряет из-за изъятий больше довольства, чем максимальный штраф.\n\n**Выключено**: потеря довольства не ограничена." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Максимальный штраф" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Наибольшая потеря довольства, которую весь город может понести из-за изъятий за один раз." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Множитель цены" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Изменяет сумму, которую вы платите владельцам, чтобы забрать их здания, не вызывая недовольства города.\n\nПри 100% вы платите годовую арендную плату. Выше 100% весь город также получает довольство за каждое купленное здание." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Бонус довольства жителей" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Сколько довольства получает весь город за каждое здание, купленное при множителе цены выше 100%." },
                { Setting.kGoodwillFactorLocaleID, "Знаменитые парки или щедрые предложения за землю" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Скорость угасания бонуса" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Как быстро угасает довольство, полученное от щедрых предложений.\n\nПри 100% оно уменьшается вдвое с каждым игровым месяцем.\nПри 25% длится в четыре раза дольше.\nПри 200% угасает в два раза быстрее." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Ограничить бонус" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Включено**: город никогда не получает от щедрых предложений больше довольства, чем максимальный бонус.\n\n**Выключено**: рост довольства не ограничен." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Максимальный бонус" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Наибольший рост довольства, который весь город может получить от щедрых предложений за один раз." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Множитель цены" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Сколько вы платите за каждое изъятое здание, в процентах от годовой арендной платы.\n\nМножитель цены для рыночной цены на это не влияет." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Потеря довольства жителей" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Сколько довольства теряет весь город за каждое изъятое здание." },
                { Setting.kAngerFactorLocaleID, "Недостаток знаменитых парков или применение принудительного изъятия" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Скорость угасания штрафа" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Как быстро проходит потеря довольства из-за изъятий.\n\nПри 100% она уменьшается вдвое с каждым игровым месяцем.\nПри 25% длится в четыре раза дольше.\nПри 200% проходит в два раза быстрее." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Показывать расчёт цены" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Включено**: при сносе по рыночной цене у курсора также показывается, как складывается цена, чтобы было видно, что делает здание дорогим.\n\n**Выключено**: показывается только цена." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Аренда за год: {YEARLY_RENT}\nМножитель цены: {PRICE_SCALE}" },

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
