using System.Collections.Generic;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Changes the city's mood when a demolition of private buildings goes through.
    public partial class TakenBuildingSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private BulldozeCostSystem m_BulldozeCostSystem;
        private PublicAngerSystem m_PublicAngerSystem;
        private FairMarketFeedbackSystem m_FairMarketFeedbackSystem;
        private EntityQuery m_BuildingPreviewQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BulldozeCostSystem = World.GetOrCreateSystemManaged<BulldozeCostSystem>();
            m_PublicAngerSystem = World.GetOrCreateSystemManaged<PublicAngerSystem>();
            m_FairMarketFeedbackSystem = World.GetOrCreateSystemManaged<FairMarketFeedbackSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());

            RequireForUpdate(m_BuildingPreviewQuery);
        }

        protected override void OnUpdate()
        {
            if (!m_BulldozeModeSystem.IsBulldozing)
            {
                return;
            }

            if (m_BulldozeCostSystem.PricedMode == BulldozeMode.ImminentDomain)
            {
                RecordTakenBuildings();
            }
            else
            {
                RecordPurchases();
            }
        }

        private void RecordTakenBuildings()
        {
            int takenCount = PrivateProperty.CountBeingBulldozed(EntityManager, m_BuildingPreviewQuery);
            if (takenCount > 0)
            {
                m_PublicAngerSystem.AddTakenBuildings(takenCount);
                Mod.log.Info($"Imminent Domain used; buildings:{takenCount} anger:{m_PublicAngerSystem.Anger:0.0}");
            }
        }

        private void RecordPurchases()
        {
            List<Entity> bought = new List<Entity>();

            using NativeArray<Temp> previews = m_BuildingPreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            foreach (Temp preview in previews)
            {
                if (PrivateProperty.IsBeingBulldozed(EntityManager, preview))
                {
                    bought.Add(preview.m_Original);
                }
            }

            if (bought.Count == 0)
            {
                return;
            }

            m_FairMarketFeedbackSystem.AddPurchases(bought);

            if (Mod.Settings.FairMarketPricePercent > 100)
            {
                m_PublicAngerSystem.AddGenerousPurchases(bought.Count);
                Mod.log.Info($"Generous offer made; buildings:{bought.Count} price_scale:{Mod.Settings.FairMarketPricePercent} goodwill:{m_PublicAngerSystem.Goodwill:0.0}");
            }
        }
    }
}
