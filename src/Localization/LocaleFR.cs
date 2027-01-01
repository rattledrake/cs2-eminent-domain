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
                { m_Setting.GetOptionTabLocaleID(Setting.kTabGameplay), "Gameplay" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDefault), "Paramètres par défaut" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionControls), "Commandes" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionFairMarket), "Valeur du marché" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionImminentDomain), "Expropriation" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kSectionDebug), "Débogage" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableMod)), "Activer le mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableMod)), "**Activé** : le mod fixe le coût de démolition des bâtiments privés et la réaction de la ville.\n\n**Désactivé** : la démolition fonctionne comme dans le jeu de base." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DefaultMode)), "Mode par défaut" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.DefaultMode)), "Comment la ville acquiert les bâtiments privés, en les démolissant ou en construisant dessus, tant que vous ne maintenez pas la touche Changer de mode.\n\n**Valeur du marché** : payez aux propriétaires ce que vaut le bien.\n\n**Expropriation** : payez une fraction de ce que vaut le bien, mais mécontentez toute la ville." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SwapModeKey)), "Changer de mode" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SwapModeKey)), "Maintenez cette touche pendant la démolition, ou en construisant sur des bâtiments privés, pour utiliser l'autre mode." },
                { m_Setting.GetBindingKeyLocaleID(Setting.kSwapModeAction), "Changer de mode de démolition" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapImminentDomainPenalty)), "Plafonner la pénalité" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapImminentDomainPenalty)), "**Activé** : la ville ne perd jamais plus de bonheur à cause des expropriations que la pénalité maximale.\n\n**Désactivé** : la perte de bonheur n'a pas de limite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Pénalité maximale" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyCap)), "Le bonheur maximal que toute la ville peut perdre à la fois à cause des expropriations." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.FairMarketPricePercent)), "Échelle de prix" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.FairMarketPricePercent)), "Ajuste ce que vous payez aux propriétaires pour prendre leurs bâtiments sans mécontenter la ville.\n\nÀ 100 %, vous payez un an de loyer. Au-delà de 100 %, toute la ville gagne aussi du bonheur pour chaque bâtiment acheté." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonus)), "Bonus de bonheur des citoyens" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonus)), "Le bonheur que gagne toute la ville pour chaque bâtiment acheté avec une échelle de prix supérieure à 100 %." },
                { Setting.kGoodwillFactorLocaleID, "Parcs renommés ou offres foncières généreuses" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "Vitesse de dissipation du bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusDecaySpeed)), "La vitesse à laquelle se dissipe le bonheur gagné grâce aux offres généreuses.\n\nÀ 100 %, il diminue de moitié à chaque mois de jeu.\nÀ 25 %, il dure quatre fois plus longtemps.\nÀ 200 %, il se dissipe deux fois plus vite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CapGenerousOfferBonus)), "Plafonner le bonus" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CapGenerousOfferBonus)), "**Activé** : la ville ne gagne jamais plus de bonheur grâce aux offres généreuses que le bonus maximal.\n\n**Désactivé** : le gain de bonheur n'a pas de limite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Bonus maximal" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GenerousOfferBonusCap)), "Le bonheur maximal que toute la ville peut gagner à la fois grâce aux offres généreuses." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Échelle de prix" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPricePercent)), "Ce que vous payez pour chaque bâtiment exproprié, en pourcentage d'un an de loyer.\n\nL'échelle de prix de la valeur du marché n'a aucun effet dessus." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenalty)), "Pénalité de bonheur des citoyens" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenalty)), "Le bonheur que perd toute la ville pour chaque bâtiment exproprié." },
                { Setting.kAngerFactorLocaleID, "Manque de parcs renommés ou recours aux expropriations" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "Vitesse de dissipation de la pénalité" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ImminentDomainPenaltyDecaySpeed)), "La vitesse à laquelle se dissipe la perte de bonheur due aux expropriations.\n\nÀ 100 %, elle diminue de moitié à chaque mois de jeu.\nÀ 25 %, elle dure quatre fois plus longtemps.\nÀ 200 %, elle se dissipe deux fois plus vite." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ShowPriceBreakdown)), "Afficher le détail du prix" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ShowPriceBreakdown)), "**Activé** : lors d'une démolition à la valeur du marché, le curseur montre aussi comment le prix est calculé, pour voir ce qui rend un bâtiment cher.\n\n**Désactivé** : seul le prix est affiché." },
                { PriceBreakdownTooltipSystem.kBreakdownLocaleID, "Loyer annuel : {YEARLY_RENT}\nÉchelle de prix : {PRICE_SCALE}" },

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
