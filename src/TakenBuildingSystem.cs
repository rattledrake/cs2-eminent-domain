using Game;
using Game.Buildings;
using Game.Common;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Angers the city when a demolition under Imminent Domain goes through.
    public partial class TakenBuildingSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private BulldozeCostSystem m_BulldozeCostSystem;
        private PublicAngerSystem m_PublicAngerSystem;
        private EntityQuery m_BuildingPreviewQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BulldozeCostSystem = World.GetOrCreateSystemManaged<BulldozeCostSystem>();
            m_PublicAngerSystem = World.GetOrCreateSystemManaged<PublicAngerSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());

            RequireForUpdate(m_BuildingPreviewQuery);
        }

        protected override void OnUpdate()
        {
            bool isImminentDomain = m_BulldozeModeSystem.IsBulldozing
                && m_BulldozeCostSystem.PricedMode == BulldozeMode.ImminentDomain;
            if (!isImminentDomain)
            {
                return;
            }

            int takenCount = PrivateProperty.CountBeingBulldozed(EntityManager, m_BuildingPreviewQuery);
            if (takenCount > 0)
            {
                m_PublicAngerSystem.AddTakenBuildings(takenCount);
                Mod.log.Info($"Imminent Domain used; buildings:{takenCount} anger:{m_PublicAngerSystem.Anger:0.0}");
            }
        }
    }
}
