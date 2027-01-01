using Game;
using Game.Buildings;
using Game.Common;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Finds the private buildings the bulldozer is about to demolish, once a frame, for the other systems to share.
    public partial class BulldozeTargetSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private EntityQuery m_BuildingPreviewQuery;
        private NativeList<BulldozeTarget> m_Targets;

        // The mode in effect when the targets were found, which is the one they are priced and paid for at.
        public BulldozeMode Mode { get; private set; }

        // The private buildings in the bulldozer's current previews, or none while the player isn't bulldozing.
        public NativeArray<BulldozeTarget>.ReadOnly Targets => m_Targets.AsReadOnly();

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Building>(),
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

            bool hasPreviews = m_BulldozeModeSystem.IsBulldozing && !m_BuildingPreviewQuery.IsEmptyIgnoreFilter;
            if (!hasPreviews)
            {
                return;
            }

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
    }
}
