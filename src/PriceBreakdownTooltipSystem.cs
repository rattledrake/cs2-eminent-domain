using Game.UI;
using Game.UI.Localization;
using Game.UI.Tooltip;
using Unity.Collections;

namespace ImminentDomain
{
    // Shows how the Fair Market price is worked out at the cursor, so players can see why a building costs what it does.
    public partial class PriceBreakdownTooltipSystem : TooltipSystemBase
    {
        // Text id for the breakdown, one line for each number the price is multiplied from.
        public const string kBreakdownLocaleID = "ImminentDomain.PRICE_BREAKDOWN";

        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private StringTooltip m_Tooltip;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();

            m_Tooltip = new StringTooltip
            {
                path = "imminentDomainPriceBreakdown",
                color = TooltipColor.Info,
            };
        }

        protected override void OnUpdate()
        {
            /*
                With more than one building targeted, no single set of numbers explains the total,
                so the breakdown is only shown for one.
            */
            NativeArray<BulldozeTarget>.ReadOnly targets = m_BulldozeTargetSystem.Targets;
            bool shouldShow = Mod.Settings.ShowPriceBreakdown
                && m_BulldozeTargetSystem.Mode == BulldozeMode.FairMarket
                && targets.Length == 1;
            if (!shouldShow)
            {
                return;
            }

            m_Tooltip.value = GetText(targets[0].m_FairMarketPrice);
            AddMouseTooltip(m_Tooltip);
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
