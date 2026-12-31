using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Notifications;
using Game.Prefabs;
using Unity.Entities;

namespace ImminentDomain
{
    // Leaves out the usual thumbs-down over buildings that were bought generously.
    public partial class GenerousOfferFeedbackSystem : GameSystemBase
    {
        private readonly List<Entity> m_Buildings = new List<Entity>();

        private IconCommandSystem m_IconCommandSystem;
        private EntityQuery m_FeedbackConfigurationQuery;

        // Marks buildings about to be demolished after a generous offer.
        public void AddGenerousPurchases(IEnumerable<Entity> buildings)
        {
            m_Buildings.AddRange(buildings);
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_IconCommandSystem = World.GetOrCreateSystemManaged<IconCommandSystem>();
            m_FeedbackConfigurationQuery = GetEntityQuery(ComponentType.ReadOnly<FeedbackConfigurationData>());
        }

        protected override void OnUpdate()
        {
            if (m_Buildings.Count == 0)
            {
                return;
            }

            if (!m_FeedbackConfigurationQuery.IsEmptyIgnoreFilter)
            {
                CancelThumbsDown(m_FeedbackConfigurationQuery.GetSingleton<FeedbackConfigurationData>());
            }

            m_Buildings.Clear();
        }

        private void CancelThumbsDown(FeedbackConfigurationData feedback)
        {
            /*
                The game puts a thumbs-down over every zoned building that is demolished, in the same frame.
                For a demolished building, a later removal cancels an earlier addition of the same icon.
            */
            IconCommandBuffer iconCommands = m_IconCommandSystem.CreateCommandBuffer();
            foreach (Entity building in m_Buildings)
            {
                if (!EntityManager.HasComponent<Deleted>(building))
                {
                    continue;
                }

                iconCommands.Remove(building, feedback.m_SadFaceNotification);
            }
        }
    }
}
