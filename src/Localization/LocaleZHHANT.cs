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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "玩法" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "預設" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "操作" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "市價" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "強制徵收" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "除錯" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "啟用模組" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**啟用**：由模組決定剷平私人建築的費用以及城市的反應。\n\n**停用**：剷平與基礎遊戲相同。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "預設模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "未按住「切換模式」鍵時，透過剷平或在其上建造來徵收私人建築的方式。\n\n**市價**：按房產的價值向業主付款。\n\n**強制徵收**：只需支付房產價值的一部分，但會引起全城不滿。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "切換模式" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "剷平建築或在私人建築上建造時按住此鍵，即可使用另一模式。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "切換剷平模式" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "限制懲罰" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**啟用**：城市因強制徵收損失的幸福指數永遠不會超過最大懲罰。\n\n**停用**：幸福指數損失沒有上限。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "最大懲罰" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "整個城市在同一時間因強制徵收最多損失的幸福指數。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "價格比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "調整你向業主支付的金額，以便在不引起城市不滿的情況下徵收建築。\n\n設為100%時，需支付一年的租金。高於100%時，每購買一棟建築，整個城市還會獲得幸福指數。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "市民幸福指數獎勵" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "價格比例高於100%時，每購買一棟建築，整個城市獲得的幸福指數。" },
                { Setting.kGoodwillFactorLocaleID, "知名公園或慷慨的土地收購" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "獎勵衰減速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "因慷慨收購獲得的幸福指數消退的速度。\n\n在100%時，增益每過一個遊戲月就會減半。\n在25%時，持續時間延長至四倍。\n在200%時，消退速度加快一倍。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "限制獎勵" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**啟用**：城市因慷慨收購獲得的幸福指數永遠不會超過最大獎勵。\n\n**停用**：幸福指數增益沒有上限。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "最大獎勵" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "整個城市在同一時間因慷慨收購最多獲得的幸福指數。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "價格比例" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "每強制徵收一棟建築所支付的金額，以一年租金的百分比計算。\n\n不受市價的價格比例影響。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "市民幸福指數懲罰" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "每強制徵收一棟建築，整個城市損失的幸福指數。" },
                { Setting.kAngerFactorLocaleID, "缺乏知名公園或實施強制徵收" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "懲罰衰減速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "因強制徵收損失的幸福指數恢復的速度。\n\n在100%時，損失每過一個遊戲月就會減半。\n在25%時，持續時間延長至四倍。\n在200%時，恢復速度加快一倍。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "顯示價格明細" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**啟用**：按市價剷平時，游標處還會顯示價格的計算方式，方便你看出建築為何昂貴。\n\n**停用**：只顯示價格。" },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "年租金：{YEARLY_RENT}\n價格比例：{PRICE_SCALE}" },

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
