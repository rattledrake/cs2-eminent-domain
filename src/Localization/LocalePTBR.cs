using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for pt-BR.
    public class LocalePTBR : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocalePTBR(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Geral" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Demolição" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modo padrão" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Como o buldôzer adquire edifícios privados quando você não está segurando a tecla do outro modo.\n\n**Valor de mercado**: pague aos proprietários o que o imóvel vale.\n\n**Desapropriação**: pague uma pequena taxa fixa, mas desagrade a cidade inteira." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Segurar para o outro modo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Segure esta tecla ao demolir para usar o modo que não é o padrão." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Segurar para o outro modo" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Preço pelo valor de mercado" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajusta o custo do modo Valor de mercado. Em 100%, você paga um ano de aluguel multiplicado pelo nível do edifício." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Taxa de desapropriação" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "A taxa fixa por edifício desapropriado, seja qual for o seu valor." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalidade de felicidade por desapropriação" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Quanta felicidade a cidade inteira perde por edifício desapropriado. O total nunca passa de 20 e cai pela metade a cada mês do jogo." },
                { Setting.kAngerFactorLocaleID, "Uso de desapropriações" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versão" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "A versão instalada do mod.\n\nInclua esta informação ao registrar um relatório de erro." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Canal de lançamento" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Valor de mercado" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Desapropriação" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
