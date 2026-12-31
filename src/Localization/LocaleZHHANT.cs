using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for zh-HANT.
    public class LocaleZHHANT : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleZHHANT(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "綜合" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "剷平" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "預設模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "未按住另一模式的按鍵時，推土機徵收私人建築的方式。\n\n**市價**：按房產的價值向業主付款。\n\n**強制徵收**：只需支付少量固定費用，但會引起全城不滿。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "按住以使用另一模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "剷平建築時按住此鍵，即可使用非預設的模式。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "按住以使用另一模式" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "市價比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "調整市價模式的費用。設為100%時，需支付一年租金乘以建築等級的金額。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "強制徵收費用" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "每徵收一棟建築所支付的固定費用，與其價值無關。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "強制徵收的幸福指數懲罰" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "每強制徵收一棟建築，整個城市損失的幸福指數。總損失不會超過20，並且每過一個遊戲月就會減半。" },
                { Setting.kAngerFactorLocaleID, "實施強制徵收" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "版本" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "目前安裝的模組版本。\n\n提交錯誤報告時請附上此資訊。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "發布通道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "市價" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "強制徵收" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
