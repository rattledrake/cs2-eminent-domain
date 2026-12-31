using Game.Buildings;
using Game.Common;
using Game.Tools;
using Game.UI.Localization;
using Game.UI.Tooltip;
using Unity.Entities;

namespace ImminentDomain
{
    // Shows the active mode at the cursor while the bulldozer points at a private building.
    public partial class BulldozeModeTooltipSystem : TooltipSystemBase
    {
        private const string kFairMarketIcon = "Media/Game/Icons/Happy.svg";
        private const string kImminentDomainIcon = "Media/Game/Icons/Sad.svg";

        private BulldozeModeSystem m_BulldozeModeSystem;
        private EntityQuery m_PreviewQuery;
        private StringTooltip m_FairMarketTooltip;
        private StringTooltip m_ImminentDomainTooltip;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_PreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());

            m_FairMarketTooltip = CreateTooltip(BulldozeMode.FairMarket, kFairMarketIcon, TooltipColor.Info);
            m_ImminentDomainTooltip = CreateTooltip(BulldozeMode.ImminentDomain, kImminentDomainIcon, TooltipColor.Warning);

            RequireForUpdate(m_PreviewQuery);
        }

        protected override void OnUpdate()
        {
            if (!m_BulldozeModeSystem.IsBulldozing)
            {
                return;
            }

            int targetCount = PrivateProperty.CountBeingBulldozed(EntityManager, m_PreviewQuery);
            if (targetCount > 0)
            {
                ShowMode();
            }
        }

        private void ShowMode()
        {
            StringTooltip tooltip = m_BulldozeModeSystem.ActiveMode == BulldozeMode.FairMarket
                ? m_FairMarketTooltip
                : m_ImminentDomainTooltip;
            AddMouseTooltip(tooltip);
        }

        private static StringTooltip CreateTooltip(BulldozeMode mode, string icon, TooltipColor color)
        {
            return new StringTooltip
            {
                path = $"imminentDomain{mode}",
                icon = icon,
                color = color,
                value = LocalizedString.Id(Mod.Settings.GetEnumValueLocaleID(mode)),
            };
        }
    }
}
