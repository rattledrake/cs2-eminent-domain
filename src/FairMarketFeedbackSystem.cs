using Game;
using Game.Common;
using Game.Notifications;
using Game.Prefabs;
using Game.Tools;
using Unity.Entities;

namespace ImminentDomain
{
    // Leaves out the usual thumbs-down over buildings that were bought at a fair market price.
    public partial class FairMarketFeedbackSystem : GameSystemBase
    {
        private ToolSystem m_ToolSystem;
        private BulldozeModeSystem m_BulldozeModeSystem;
        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private IconCommandSystem m_IconCommandSystem;
        private EntityQuery m_FeedbackConfigurationQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();
            m_IconCommandSystem = World.GetOrCreateSystemManaged<IconCommandSystem>();
            m_FeedbackConfigurationQuery = GetEntityQuery(ComponentType.ReadOnly<FeedbackConfigurationData>());

            RequireForUpdate(m_FeedbackConfigurationQuery);
        }

        protected override void OnUpdate()
        {
            bool wereBought = m_BulldozeModeSystem.IsBulldozing
                && m_ToolSystem.applyMode == ApplyMode.Apply
                && m_BulldozeTargetSystem.Mode == BulldozeMode.FairMarket
                && m_BulldozeTargetSystem.Targets.Length > 0;
            if (wereBought)
            {
                CancelThumbsDown(m_FeedbackConfigurationQuery.GetSingleton<FeedbackConfigurationData>());
            }
        }

        private void CancelThumbsDown(FeedbackConfigurationData feedback)
        {
            /*
                The game puts a thumbs-down over every zoned building that is demolished, in the same frame.
                For a demolished building, a later removal cancels an earlier addition of the same icon.
            */
            IconCommandBuffer iconCommands = m_IconCommandSystem.CreateCommandBuffer();
            foreach (BulldozeTarget target in m_BulldozeTargetSystem.Targets)
            {
                if (!EntityManager.HasComponent<Deleted>(target.m_Building))
                {
                    continue;
                }

                iconCommands.Remove(target.m_Building, feedback.m_SadFaceNotification);
            }
        }
    }
}
