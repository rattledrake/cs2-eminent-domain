using Game.UI.Localization;
using Game.UI.Tooltip;

namespace ImminentDomain
{
    // Shows the active mode at the cursor while a tool is about to demolish a private building.
    public partial class BulldozeModeTooltipSystem : TooltipSystemBase
    {
        private const string kFairMarketIcon = "Media/Game/Icons/Happy.svg";
        private const string kImminentDomainIcon = "Media/Game/Icons/Sad.svg";

        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private StringTooltip m_FairMarketTooltip;
        private StringTooltip m_ImminentDomainTooltip;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();

            m_FairMarketTooltip = CreateTooltip(BulldozeMode.FairMarket, kFairMarketIcon, TooltipColor.Info);
            m_ImminentDomainTooltip = CreateTooltip(BulldozeMode.ImminentDomain, kImminentDomainIcon, TooltipColor.Warning);
        }

        protected override void OnUpdate()
        {
            if (m_BulldozeTargetSystem.Targets.Length == 0)
            {
                return;
            }

            StringTooltip tooltip = m_BulldozeTargetSystem.Mode == BulldozeMode.FairMarket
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
