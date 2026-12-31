using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for zh-HANS.
    public class LocaleZHHANS : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleZHHANS(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "综合" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "铲平" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "默认模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "未按住另一模式的按键时，推土机征收私人建筑的方式。\n\n**市场价**：按房产的价值向业主付款。\n\n**强制征收**：只需支付少量固定费用，但会引起全城不满。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "按住以使用另一模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "铲平建筑时按住此键，即可使用非默认的模式。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "按住以使用另一模式" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "市场价比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "调整市场价模式的费用。设为100%时，需支付一年租金乘以建筑等级的金额。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "强制征收费用" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "每征收一栋建筑所支付的固定费用，与其价值无关。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "强制征收的幸福感惩罚" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "每强制征收一栋建筑，整个城市损失的幸福感。总损失不会超过20，并且每过一个游戏月就会减半。" },
                { Setting.kAngerFactorLocaleID, "实施强制征收" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "版本" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "已安装的模组版本。\n\n提交错误报告时请附上此信息。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "发布渠道" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "市场价" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "强制征收" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
