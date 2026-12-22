using Game.Buildings;
using Game.Common;
using Game.Tools;
using Game.UI.Localization;
using Game.UI.Tooltip;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Shows the active mode at the cursor while the bulldozer points at a private building.
    public partial class BulldozeModeTooltipSystem : TooltipSystemBase
    {
        private const string kFairMarketIcon = "Media/Game/Icons/Money.svg";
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
            bool isTargetingPrivateProperty = m_BulldozeModeSystem.IsBulldozing && HasPrivateTarget();
            if (isTargetingPrivateProperty)
            {
                bool isFairMarket = m_BulldozeModeSystem.ActiveMode == BulldozeMode.FairMarket;
                AddMouseTooltip(isFairMarket ? m_FairMarketTooltip : m_ImminentDomainTooltip);
            }
        }

        private bool HasPrivateTarget()
        {
            using NativeArray<Temp> previews = m_PreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            foreach (Temp preview in previews)
            {
                bool isDemolition = (preview.m_Flags & TempFlags.Delete) != 0 && (preview.m_Flags & TempFlags.Cancel) == 0;
                if (isDemolition && PrivateProperty.IsPrivate(EntityManager, preview.m_Original))
                {
                    return true;
                }
            }

            return false;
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
