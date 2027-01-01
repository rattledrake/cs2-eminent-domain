using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for es-ES.
    public class LocaleES : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleES(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "General" },
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Jugabilidad" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Por defecto" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Controles" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Valor de mercado" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Expropiación" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Depuración" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Habilitar mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Habilitado**: el mod decide cuánto cuesta demoler edificios privados y cómo reacciona la ciudad.\n\n**Deshabilitado**: la demolición funciona como en el juego base." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modo predeterminado" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Cómo adquiere la ciudad los edificios privados, al demolerlos o construir sobre ellos, si no mantienes pulsada la tecla Cambiar modo.\n\n**Valor de mercado**: paga a los propietarios lo que vale la propiedad.\n\n**Expropiación**: paga una fracción de lo que vale la propiedad, pero disgusta a toda la ciudad." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Cambiar modo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Mantén pulsada esta tecla al demoler, o al construir sobre edificios privados, para usar el otro modo." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Cambiar modo de demolición" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Limitar penalización" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Habilitado**: la ciudad nunca pierde por expropiaciones más felicidad que la penalización máxima.\n\n**Deshabilitado**: la pérdida de felicidad no tiene límite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Penalización máxima" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "La felicidad máxima que puede perder toda la ciudad por expropiaciones a la vez." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Escala de precio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajusta lo que pagas a los propietarios para quedarte con sus edificios sin disgustar a la ciudad.\n\nAl 100 %, pagas un año de alquiler. Por encima del 100 %, toda la ciudad también gana felicidad por cada edificio que compras." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Bonificación de felicidad ciudadana" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Cuánta felicidad gana toda la ciudad por cada edificio que compras con una escala de precio superior al 100 %." },
                { Setting.kGoodwillFactorLocaleID, "Parques de renombre u ofertas generosas por terrenos" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Velocidad de disminución de la bonificación" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "La rapidez con la que se desvanece la felicidad ganada por ofertas generosas.\n\nAl 100 %, se reduce a la mitad con cada mes del juego.\nAl 25 %, dura cuatro veces más.\nAl 200 %, se desvanece el doble de rápido." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Limitar bonificación" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Habilitado**: la ciudad nunca gana por ofertas generosas más felicidad que la bonificación máxima.\n\n**Deshabilitado**: la ganancia de felicidad no tiene límite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Bonificación máxima" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "La felicidad máxima que puede ganar toda la ciudad por ofertas generosas a la vez." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Escala de precio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Lo que pagas por cada edificio que expropias, como porcentaje de un año de alquiler.\n\nLa escala de precio del valor de mercado no le afecta." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalización de felicidad ciudadana" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Cuánta felicidad pierde toda la ciudad por cada edificio que expropias." },
                { Setting.kAngerFactorLocaleID, "Falta de parques de renombre o uso de expropiaciones" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Velocidad de disminución de la penalización" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "La rapidez con la que se desvanece la felicidad perdida por expropiaciones.\n\nAl 100 %, la pérdida se reduce a la mitad con cada mes del juego.\nAl 25 %, dura cuatro veces más.\nAl 200 %, se desvanece el doble de rápido." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Mostrar desglose del precio" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Habilitado**: al demoler a valor de mercado, el cursor también muestra cómo se calcula el precio, para que veas qué encarece un edificio.\n\n**Deshabilitado**: solo se muestra el precio." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Alquiler anual: {YEARLY_RENT}\nEscala de precio: {PRICE_SCALE}" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versión" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "La versión instalada del mod.\n\nInclúyela cuando informes de un error." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Canal de versión" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Valor de mercado" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Expropiación" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
