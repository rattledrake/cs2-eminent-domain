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
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "撤去" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "既定のモード" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "もう一方のモードのキーを押していないときに、民間の建物を取得する方法です。\n\n**市場価格**：所有者に物件の価値に見合う金額を支払います。\n\n**強制収用**：少額の定額料金で済みますが、都市全体の不満を招きます。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "押している間、別モード" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "撤去中にこのキーを押し続けると、既定ではないほうのモードを使用します。" },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "押している間、別モード" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "市場価格の倍率" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "市場価格モードの費用を調整します。100%の場合、1年分の賃料に建物のレベルを掛けた金額を支払います。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "強制収用の料金" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "強制収用する建物1棟ごとの定額料金です。建物の価値は影響しません。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "強制収用による幸福度の低下" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "強制収用する建物1棟ごとに都市全体で低下する幸福度です。合計が20を超えることはなく、ゲーム内で1か月経つごとに半減します。" },
                { Setting.kAngerFactorLocaleID, "強制収用の実施" },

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
