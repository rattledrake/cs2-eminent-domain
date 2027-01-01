using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for ja-JP.
    public class LocaleJA : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleJA(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "一般" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "ゲームプレイ" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "デフォルト" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "操作" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "市場価格" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "強制収用" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "デバッグ" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "MODを有効化" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**有効**：民間の建物を撤去する費用と都市の反応をMODが決めます。\n\n**無効**：撤去はベースゲームと同じように動作します。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "既定のモード" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "「モード切替」キーを押していないときに、撤去や上への建設で民間の建物を取得する方法です。\n\n**市場価格**：所有者に物件の価値に見合う金額を支払います。\n\n**強制収用**：物件の価値の一部を支払うだけで済みますが、都市全体の不満を招きます。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "モード切替" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "撤去中、または民間の建物の上に建設するときにこのキーを押し続けると、もう一方のモードを使用します。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "撤去モードを切替" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "ペナルティを制限" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**有効**：強制収用で都市が失う幸福度は、最大ペナルティを超えません。\n\n**無効**：幸福度の低下に上限はありません。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "最大ペナルティ" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "強制収用によって都市全体が一度に失う幸福度の最大値です。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "価格倍率" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "都市の不満を招かずに建物を取得するため、所有者に支払う金額を調整します。\n\n100%の場合、1年分の賃料を支払います。100%を超えると、建物を購入するたびに都市全体の幸福度も上がります。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "市民の幸福度ボーナス" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "価格倍率が100%を超える状態で建物を1棟購入するごとに都市全体で上昇する幸福度です。" },
                { Setting.kGoodwillFactorLocaleID, "有名な公園または寛大な用地買収" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "ボーナスの減衰速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "寛大な買収で得た幸福度が薄れていく速さです。\n\n100%では、ゲーム内で1か月経つごとに半減します。\n25%では4倍長く続きます。\n200%では2倍の速さで薄れます。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "ボーナスを制限" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**有効**：寛大な買収で都市が得る幸福度は、最大ボーナスを超えません。\n\n**無効**：幸福度の上昇に上限はありません。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "最大ボーナス" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "寛大な買収によって都市全体が一度に得る幸福度の最大値です。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "価格倍率" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "強制収用する建物1棟ごとに支払う金額を、1年分の賃料に対する割合で指定します。\n\n市場価格の価格倍率の影響は受けません。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "市民の幸福度ペナルティ" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "強制収用する建物1棟ごとに都市全体で低下する幸福度です。" },
                { Setting.kAngerFactorLocaleID, "有名な公園の不足または強制収用の実施" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "ペナルティの減衰速度" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "強制収用で低下した幸福度が回復していく速さです。\n\n100%では、低下分はゲーム内で1か月経つごとに半減します。\n25%では4倍長く続きます。\n200%では2倍の速さで回復します。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "価格の内訳を表示" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**有効**：市場価格で撤去するとき、価格の計算方法もカーソルに表示され、建物が高くなる理由を確認できます。\n\n**無効**：価格のみが表示されます。" },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "年間賃料：{YEARLY_RENT}\n価格倍率：{PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "バージョン" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "インストールされているMODのバージョンです。\n\n不具合を報告する際に記載してください。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "リリースチャンネル" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "市場価格" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "強制収用" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
