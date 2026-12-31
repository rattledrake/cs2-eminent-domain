using System.Collections.Generic;
using Colossal;

namespace ImminentDomain
{
    // Display text for fr-FR.
    public class LocaleFR : IDictionarySource
    {
        private readonly Setting m_Setting;

        // Takes the settings whose text ids the entries are keyed by.
        public LocaleFR(Setting setting)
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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGeneral), "Général" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionBulldozing), "Démolition" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Mode par défaut" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Comment le bulldozer acquiert les bâtiments privés tant que vous ne maintenez pas la touche de l'autre mode.\n\n**Valeur du marché** : payez aux propriétaires ce que vaut le bien.\n\n**Expropriation** : payez un petit forfait, mais mécontentez toute la ville." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Maintenir pour l'autre mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Maintenez cette touche pendant la démolition pour utiliser le mode qui n'est pas celui par défaut." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Maintenir pour l'autre mode" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Prix à la valeur du marché" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajuste le coût du mode Valeur du marché. À 100 %, vous payez un an de loyer multiplié par le niveau du bâtiment." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainFee)), "Forfait d'expropriation" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainFee)), "Le forfait pour chaque bâtiment exproprié, quelle que soit sa valeur." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Pénalité de bonheur d'expropriation" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Le bonheur que perd toute la ville pour chaque bâtiment exproprié. Le total ne dépasse jamais 20 et diminue de moitié à chaque mois de jeu." },
                { Setting.kAngerFactorLocaleID, "Recours aux expropriations" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ModVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ModVersion)), "La version installée du mod.\n\nIndiquez-la lorsque vous signalez un bug." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReleaseChannel)), "Canal de publication" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReleaseChannel)), "" },

                { m_Setting.GetEnumValueLocaleID(BulldozeMode.FairMarket), "Valeur du marché" },
                { m_Setting.GetEnumValueLocaleID(BulldozeMode.ImminentDomain), "Expropriation" },
            };
        }

        // Nothing to release.
        public void Unload()
        {
        }
    }
}
