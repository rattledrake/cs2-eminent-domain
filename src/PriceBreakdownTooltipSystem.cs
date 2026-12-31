using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Game.UI;
using Game.UI.Localization;
using Game.UI.Tooltip;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Shows how the Fair Market price is worked out at the cursor, so players can see why a building costs what it does.
    public partial class PriceBreakdownTooltipSystem : TooltipSystemBase
    {
        // Text id for the breakdown, one line for each number the price is multiplied from.
        public const string kBreakdownLocaleID = "ImminentDomain.PRICE_BREAKDOWN";

        private BulldozeModeSystem m_BulldozeModeSystem;
        private EntityQuery m_PreviewQuery;
        private EntityQuery m_EconomyQuery;
        private EntityQuery m_TimeSettingsQuery;
        private StringTooltip m_Tooltip;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_PreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());
            m_EconomyQuery = GetEntityQuery(ComponentType.ReadOnly<EconomyParameterData>());
            m_TimeSettingsQuery = GetEntityQuery(ComponentType.ReadOnly<TimeSettingsData>());

            m_Tooltip = new StringTooltip
            {
                path = "imminentDomainPriceBreakdown",
                color = TooltipColor.Info,
            };

            RequireForUpdate(m_PreviewQuery);
            RequireForUpdate(m_EconomyQuery);
            RequireForUpdate(m_TimeSettingsQuery);
        }

        protected override void OnUpdate()
        {
            bool shouldShow = Mod.Settings.ShowPriceBreakdown
                && m_BulldozeModeSystem.IsBulldozing
                && m_BulldozeModeSystem.ActiveMode == BulldozeMode.FairMarket;
            if (!shouldShow)
            {
                return;
            }

            Entity building = GetOnlyBuildingBeingBulldozed();
            if (building == Entity.Null)
            {
                return;
            }

            int yearlyRent = PropertyValuation.GetFairMarketPrice(
                EntityManager,
                building,
                m_EconomyQuery.GetSingleton<EconomyParameterData>(),
                m_TimeSettingsQuery.GetSingleton<TimeSettingsData>().m_DaysPerYear);

            m_Tooltip.value = GetText(yearlyRent);
            AddMouseTooltip(m_Tooltip);
        }

        // The building in the only private demolition preview, or nothing when there are none or several.
        private Entity GetOnlyBuildingBeingBulldozed()
        {
            /*
                With more than one building targeted, no single set of numbers explains the total,
                so the breakdown is only shown for one.
            */
            Entity building = Entity.Null;

            using NativeArray<Temp> previews = m_PreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            foreach (Temp preview in previews)
            {
                if (!PrivateProperty.IsBeingBulldozed(EntityManager, preview))
                {
                    continue;
                }

                if (building != Entity.Null)
                {
                    return Entity.Null;
                }

                building = preview.m_Original;
            }

            return building;
        }

        private static LocalizedString GetText(int yearlyRent)
        {
            return LocalizedString.Id(
                kBreakdownLocaleID,
                ("YEARLY_RENT", new LocalizedNumber<int>(yearlyRent, Unit.kMoney)),
                ("PRICE_SCALE", new LocalizedNumber<int>(Mod.Settings.FairMarketPricePercent, Unit.kPercentage)));
        }
    }
}
