using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for ko-KR.
    public class LocaleKO : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleKO(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "일반" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "게임플레이" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "기본" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "조작" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "시장 가격" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "강제 수용" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "디버그" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "모드 활성화" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**활성화**: 민간 건물 철거 비용과 도시의 반응을 모드가 정합니다.\n\n**비활성화**: 철거가 기본 게임과 같이 작동합니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "기본 모드" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "모드 전환 키를 누르고 있지 않을 때 철거하거나 그 위에 건설하여 민간 건물을 취득하는 방식입니다.\n\n**시장 가격**: 소유주에게 부동산의 가치만큼 지불합니다.\n\n**강제 수용**: 부동산 가치의 일부만 지불하지만 도시 전체의 불만을 삽니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "모드 전환" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "철거하거나 민간 건물 위에 건설할 때 이 키를 누르고 있으면 다른 모드를 사용합니다." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "철거 모드 전환" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "페널티 제한" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**활성화**: 강제 수용으로 도시가 잃는 행복이 최대 페널티를 넘지 않습니다.\n\n**비활성화**: 행복 감소에 제한이 없습니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "최대 페널티" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "강제 수용으로 도시 전체가 한 번에 잃을 수 있는 최대 행복입니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "가격 배율" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "도시의 불만을 사지 않고 건물을 취득하기 위해 소유주에게 지불하는 금액을 조정합니다.\n\n100%일 때 1년 치 임대료를 지불합니다. 100%를 넘으면 건물을 매입할 때마다 도시 전체의 행복도 올라갑니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "시민 행복 보너스" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "가격 배율이 100%를 넘을 때 건물을 매입할 때마다 도시 전체가 얻는 행복입니다." },
                { Setting.kGoodwillFactorLocaleID, "유명 공원 또는 후한 토지 매입 제안" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "보너스 감소 속도" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "후한 매입 제안으로 얻은 행복이 사라지는 속도입니다.\n\n100%에서는 게임 내 한 달이 지날 때마다 절반으로 줄어듭니다.\n25%에서는 4배 더 오래 지속됩니다.\n200%에서는 2배 더 빨리 사라집니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "보너스 제한" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**활성화**: 후한 매입 제안으로 도시가 얻는 행복이 최대 보너스를 넘지 않습니다.\n\n**비활성화**: 행복 증가에 제한이 없습니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "최대 보너스" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "후한 매입 제안으로 도시 전체가 한 번에 얻을 수 있는 최대 행복입니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "가격 배율" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "강제 수용하는 건물마다 지불하는 금액으로, 1년 치 임대료에 대한 비율입니다.\n\n시장 가격의 가격 배율은 영향을 주지 않습니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "시민 행복 페널티" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "강제 수용하는 건물마다 도시 전체가 잃는 행복입니다." },
                { Setting.kAngerFactorLocaleID, "유명 공원 부족 또는 강제 수용 시행" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "페널티 감소 속도" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "강제 수용으로 잃은 행복이 회복되는 속도입니다.\n\n100%에서는 감소량이 게임 내 한 달이 지날 때마다 절반으로 줄어듭니다.\n25%에서는 4배 더 오래 지속됩니다.\n200%에서는 2배 더 빨리 회복됩니다." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "가격 내역 표시" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**활성화**: 시장 가격으로 철거할 때 가격이 어떻게 계산되는지도 커서에 표시되어, 건물이 비싼 이유를 확인할 수 있습니다.\n\n**비활성화**: 가격만 표시됩니다." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "연간 임대료: {YEARLY_RENT}\n가격 배율: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "버전" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "설치된 모드의 버전입니다.\n\n버그를 신고할 때 이 정보를 포함해 주세요." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "릴리스 채널" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "시장 가격" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "강제 수용" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
