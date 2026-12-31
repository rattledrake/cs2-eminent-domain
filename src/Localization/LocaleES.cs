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
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Demolición" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Modo predeterminado" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Cómo adquiere la excavadora los edificios privados si no mantienes pulsada la tecla del otro modo.\n\n**Valor de mercado**: paga a los propietarios lo que vale la propiedad.\n\n**Expropiación**: paga una pequeña tarifa fija, pero disgusta a toda la ciudad." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Mantener para el otro modo" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Mantén pulsada esta tecla al demoler para usar el modo que no es el predeterminado." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Mantener para el otro modo" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Precio a valor de mercado" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajusta el coste del modo Valor de mercado. Al 100 %, pagas un año de alquiler multiplicado por el nivel del edificio." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Tarifa de expropiación" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "La tarifa fija por cada edificio que expropias, sea cual sea su valor." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Penalización de felicidad por expropiación" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Cuánta felicidad pierde toda la ciudad por cada edificio que expropias. El total nunca supera 20 y se reduce a la mitad con cada mes del juego." },
                { Setting.kAngerFactorLocaleID, "Uso de expropiaciones" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Versión" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "La versión instalada del mod.\n\nInclúyela al informar de un error." },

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
