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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Jogabilidade" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Padrão" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Controles" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Valor de mercado" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Desapropriação" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Depuração" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Habilitar mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Habilitado**: o mod define quanto custa demolir edifícios privados e como a cidade reage.\n\n**Desabilitado**: a demolição funciona como no jogo base." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modo padrão" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Como a cidade adquire edifícios privados, ao demoli-los ou construir sobre eles, quando você não está segurando a tecla Trocar modo.\n\n**Valor de mercado**: pague aos proprietários o que o imóvel vale.\n\n**Desapropriação**: pague uma fração do que o imóvel vale, mas desagrade a cidade inteira." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Trocar modo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Segure esta tecla ao demolir, ou ao construir sobre edifícios privados, para usar o outro modo." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Trocar modo de demolição" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Limitar penalidade" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Habilitado**: a cidade nunca perde com desapropriações mais felicidade do que a penalidade máxima.\n\n**Desabilitado**: a perda de felicidade não tem limite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Penalidade máxima" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "O máximo de felicidade que a cidade inteira pode perder de uma vez com desapropriações." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Escala de preço" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajusta quanto você paga aos proprietários para ficar com os edifícios sem desagradar a cidade.\n\nEm 100%, você paga um ano de aluguel. Acima de 100%, a cidade inteira também ganha felicidade a cada edifício que você compra." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Bônus de felicidade dos cidadãos" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Quanta felicidade a cidade inteira ganha por edifício que você compra com uma escala de preço acima de 100%." },
                { Setting.kGoodwillFactorLocaleID, "Parques renomados ou ofertas generosas por terrenos" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Velocidade de dissipação do bônus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "A rapidez com que a felicidade ganha com ofertas generosas se dissipa.\n\nEm 100%, ela cai pela metade a cada mês do jogo.\nEm 25%, dura quatro vezes mais.\nEm 200%, se dissipa duas vezes mais rápido." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Limitar bônus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Habilitado**: a cidade nunca ganha com ofertas generosas mais felicidade do que o bônus máximo.\n\n**Desabilitado**: o ganho de felicidade não tem limite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Bônus máximo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "O máximo de felicidade que a cidade inteira pode ganhar de uma vez com ofertas generosas." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Escala de preço" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Quanto você paga por cada edifício que desapropria, como porcentagem de um ano de aluguel.\n\nA escala de preço do valor de mercado não o afeta." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalidade de felicidade dos cidadãos" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Quanta felicidade a cidade inteira perde por edifício que você desapropria." },
                { Setting.kAngerFactorLocaleID, "Falta de parques renomados ou uso de desapropriações" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Velocidade de dissipação da penalidade" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "A rapidez com que a perda de felicidade causada por desapropriações se dissipa.\n\nEm 100%, ela cai pela metade a cada mês do jogo.\nEm 25%, dura quatro vezes mais.\nEm 200%, se dissipa duas vezes mais rápido." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Mostrar detalhamento do preço" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Habilitado**: ao demolir pelo valor de mercado, o cursor também mostra como o preço é calculado, para você ver o que deixa um edifício caro.\n\n**Desabilitado**: só o preço é mostrado." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Aluguel anual: {YEARLY_RENT}\nEscala de preço: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versão" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "A versão instalada do mod.\n\nInclua esta informação ao relatar um erro." },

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
