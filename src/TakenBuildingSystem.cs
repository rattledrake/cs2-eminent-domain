using Game;

namespace ImminentDomain
{
    // Changes the city's mood when a demolition of private buildings goes through.
    public partial class TakenBuildingSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private PublicAngerSystem m_PublicAngerSystem;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();
            m_PublicAngerSystem = World.GetOrCreateSystemManaged<PublicAngerSystem>();
        }

        protected override void OnUpdate()
        {
            int buildingCount = m_BulldozeTargetSystem.Targets.Length;
            bool hasTargets = m_BulldozeModeSystem.IsBulldozing && buildingCount > 0;
            if (!hasTargets)
            {
                return;
            }

            if (m_BulldozeTargetSystem.Mode == BulldozeMode.ImminentDomain)
            {
                m_PublicAngerSystem.AddTakenBuildings(buildingCount);
                Mod.log.Info($"Imminent Domain used; buildings:{buildingCount} anger:{m_PublicAngerSystem.Anger:0.0}");
            }
            else if (Mod.Settings.FairMarketPricePercent > 100)
            {
                m_PublicAngerSystem.AddGenerousPurchases(buildingCount);
                Mod.log.Info($"Generous offer made; buildings:{buildingCount} price_scale:{Mod.Settings.FairMarketPricePercent} goodwill:{m_PublicAngerSystem.Goodwill:0.0}");
            }
        }
    }
}
