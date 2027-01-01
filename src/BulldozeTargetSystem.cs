using Game;
using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Finds the private buildings about to be demolished and what they are worth, once a frame, for the other systems to share.
    public partial class BulldozeTargetSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private EntityQuery m_BuildingPreviewQuery;
        private EntityQuery m_BuiltOverBuildingQuery;
        private EntityQuery m_EconomyQuery;
        private EntityQuery m_TimeSettingsQuery;
        private NativeList<BulldozeTarget> m_Targets;

        // The mode in effect when the targets were found, which is the one they are priced and paid for at.
        public BulldozeMode Mode { get; private set; }

        // The private buildings being bulldozed or built over, or none while the player isn't using a tool.
        public NativeArray<BulldozeTarget>.ReadOnly Targets => m_Targets.AsReadOnly();

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());
            m_BuiltOverBuildingQuery = GetEntityQuery(
                ComponentType.ReadOnly<Warning>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Temp>(),
                ComponentType.Exclude<Deleted>());
            m_EconomyQuery = GetEntityQuery(ComponentType.ReadOnly<EconomyParameterData>());
            m_TimeSettingsQuery = GetEntityQuery(ComponentType.ReadOnly<TimeSettingsData>());
            m_Targets = new NativeList<BulldozeTarget>(Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            m_Targets.Dispose();

            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            m_Targets.Clear();
            Mode = m_BulldozeModeSystem.ActiveMode;

            if (!m_BulldozeModeSystem.IsUsingTool
                || !m_EconomyQuery.TryGetSingleton(out EconomyParameterData economy)
                || !m_TimeSettingsQuery.TryGetSingleton(out TimeSettingsData timeSettings))
            {
                return;
            }

            bool hasPreviews = m_BulldozeModeSystem.IsBulldozing && !m_BuildingPreviewQuery.IsEmptyIgnoreFilter;
            if (hasPreviews)
            {
                AddBulldozedBuildings(economy, timeSettings.m_DaysPerYear);
            }

            /*
                A preview that overlaps a zoned building marks the building with a warning,
                and the game demolishes every building with one when the preview is placed.
            */
            if (!m_BuiltOverBuildingQuery.IsEmptyIgnoreFilter)
            {
                AddBuiltOverBuildings(economy, timeSettings.m_DaysPerYear);
            }
        }

        private void AddBulldozedBuildings(EconomyParameterData economy, int daysPerYear)
        {
            using NativeArray<Entity> previews = m_BuildingPreviewQuery.ToEntityArray(Allocator.Temp);
            using NativeArray<Temp> temps = m_BuildingPreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            for (int i = 0; i < previews.Length; i++)
            {
                if (PrivateProperty.IsBeingBulldozed(EntityManager, temps[i]))
                {
                    AddTarget(previews[i], temps[i].m_Original, economy, daysPerYear);
                }
            }
        }

        private void AddBuiltOverBuildings(EconomyParameterData economy, int daysPerYear)
        {
            using NativeArray<Entity> buildings = m_BuiltOverBuildingQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity building in buildings)
            {
                if (PrivateProperty.IsPrivate(EntityManager, building))
                {
                    AddTarget(Entity.Null, building, economy, daysPerYear);
                }
            }
        }

        private void AddTarget(Entity preview, Entity building, EconomyParameterData economy, int daysPerYear)
        {
            m_Targets.Add(new BulldozeTarget
            {
                m_Preview = preview,
                m_Building = building,
                m_FairMarketPrice = PropertyValuation.GetFairMarketPrice(EntityManager, building, economy, daysPerYear),
            });
        }
    }
}
