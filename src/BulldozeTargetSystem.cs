using Game;
using Game.Buildings;
using Game.Common;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Finds the private buildings about to be demolished, once a frame, for the other systems to share.
    public partial class BulldozeTargetSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private EntityQuery m_BuildingPreviewQuery;
        private EntityQuery m_BuiltOverBuildingQuery;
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

            if (!m_BulldozeModeSystem.IsUsingTool)
            {
                return;
            }

            bool hasPreviews = m_BulldozeModeSystem.IsBulldozing && !m_BuildingPreviewQuery.IsEmptyIgnoreFilter;
            if (hasPreviews)
            {
                AddBulldozedBuildings();
            }

            /*
                A preview that overlaps a zoned building marks the building with a warning,
                and the game demolishes every building with one when the preview is placed.
            */
            if (!m_BuiltOverBuildingQuery.IsEmptyIgnoreFilter)
            {
                AddBuiltOverBuildings();
            }
        }

        private void AddBulldozedBuildings()
        {
            using NativeArray<Entity> previews = m_BuildingPreviewQuery.ToEntityArray(Allocator.Temp);
            using NativeArray<Temp> temps = m_BuildingPreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            for (int i = 0; i < previews.Length; i++)
            {
                if (PrivateProperty.IsBeingBulldozed(EntityManager, temps[i]))
                {
                    m_Targets.Add(new BulldozeTarget { m_Preview = previews[i], m_Building = temps[i].m_Original });
                }
            }
        }

        private void AddBuiltOverBuildings()
        {
            using NativeArray<Entity> buildings = m_BuiltOverBuildingQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity building in buildings)
            {
                if (PrivateProperty.IsPrivate(EntityManager, building))
                {
                    m_Targets.Add(new BulldozeTarget { m_Preview = Entity.Null, m_Building = building });
                }
            }
        }
    }
}
