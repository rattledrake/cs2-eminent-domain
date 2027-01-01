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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "游戏设置" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "默认" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "操作" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "市场价" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "强制征收" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Debug" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "启用模组" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**启用**：由模组决定铲平私人建筑的费用以及城市的反应。\n\n**禁用**：铲平与基础游戏相同。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "默认模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "未按住“切换模式”键时，通过铲平或在其上建造来征收私人建筑的方式。\n\n**市场价**：按房产的价值向业主付款。\n\n**强制征收**：只需支付房产价值的一部分，但会引起全城不满。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "切换模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "铲平建筑或在私人建筑上建造时按住此键，即可使用另一模式。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "切换铲平模式" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "限制惩罚" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**启用**：城市因强制征收损失的幸福感永远不会超过最大惩罚。\n\n**禁用**：幸福感损失没有上限。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "最大惩罚" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "整个城市在同一时间因强制征收最多损失的幸福感。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "价格比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "调整你向业主支付的金额，以便在不引起城市不满的情况下征收建筑。\n\n设为100%时，需支付一年的租金。高于100%时，每购买一栋建筑，整个城市还会获得幸福感。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "市民幸福感奖励" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "价格比例高于100%时，每购买一栋建筑，整个城市获得的幸福感。" },
                { Setting.kGoodwillFactorLocaleID, "知名公园或慷慨的土地收购" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "奖励衰减速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "因慷慨收购获得的幸福感消退的速度。\n\n在100%时，增益每过一个游戏月就会减半。\n在25%时，持续时间延长至四倍。\n在200%时，消退速度加快一倍。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "限制奖励" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**启用**：城市因慷慨收购获得的幸福感永远不会超过最大奖励。\n\n**禁用**：幸福感增益没有上限。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "最大奖励" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "整个城市在同一时间因慷慨收购最多获得的幸福感。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "价格比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "每强制征收一栋建筑所支付的金额，以一年租金的百分比计算。\n\n不受市场价的价格比例影响。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "市民幸福感惩罚" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "每强制征收一栋建筑，整个城市损失的幸福感。" },
                { Setting.kAngerFactorLocaleID, "缺乏知名公园或实施强制征收" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "惩罚衰减速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "因强制征收损失的幸福感恢复的速度。\n\n在100%时，损失每过一个游戏月就会减半。\n在25%时，持续时间延长至四倍。\n在200%时，恢复速度加快一倍。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "显示价格明细" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**启用**：按市场价铲平时，光标处还会显示价格的计算方式，方便你看出建筑为何昂贵。\n\n**禁用**：只显示价格。" },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "年租金：{YEARLY_RENT}\n价格比例：{PRICE_SCALE}" },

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
