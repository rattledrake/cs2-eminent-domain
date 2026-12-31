using System;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Notifications;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Sets what bulldozing a private building costs, which the game then shows, checks and charges.
    public partial class BulldozeCostSystem : GameSystemBase
    {
        private BulldozeModeSystem m_BulldozeModeSystem;
        private IconCommandSystem m_IconCommandSystem;
        private EntityQuery m_BuildingPreviewQuery;
        private EntityQuery m_UnchangedPreviewQuery;
        private EntityQuery m_ToolErrorQuery;
        private EntityQuery m_EconomyQuery;
        private EntityQuery m_TimeSettingsQuery;

        // The mode the current prices are for, which is the one a click pays for.
        public BulldozeMode PricedMode { get; private set; }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeModeSystem = World.GetOrCreateSystemManaged<BulldozeModeSystem>();
            m_IconCommandSystem = World.GetOrCreateSystemManaged<IconCommandSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadWrite<Temp>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.Exclude<Deleted>());
            m_UnchangedPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.Exclude<Updated>(),
                ComponentType.Exclude<Deleted>());
            m_ToolErrorQuery = GetEntityQuery(
                ComponentType.ReadOnly<ToolErrorData>(),
                ComponentType.ReadOnly<NotificationIconData>());
            m_EconomyQuery = GetEntityQuery(ComponentType.ReadOnly<EconomyParameterData>());
            m_TimeSettingsQuery = GetEntityQuery(ComponentType.ReadOnly<TimeSettingsData>());

            RequireForUpdate(m_BuildingPreviewQuery);
            RequireForUpdate(m_EconomyQuery);
            RequireForUpdate(m_TimeSettingsQuery);
        }

        protected override void OnUpdate()
        {
            /*
                The game only checks whether the city can afford previews that were updated this frame.
                When that check passes, it unblocks the demolition but leaves an earlier warning on screen.
            */
            if (!m_BulldozeModeSystem.IsBulldozing)
            {
                return;
            }

            PricedMode = m_BulldozeModeSystem.ActiveMode;

            bool costChanged = UpdateCosts();
            if (costChanged)
            {
                ClearMoneyWarnings();
                EntityManager.AddComponent<Updated>(m_UnchangedPreviewQuery);
            }
        }

        // Removes every "not enough money" warning, which the game adds back if it still applies.
        private void ClearMoneyWarnings()
        {
            IconCommandBuffer iconCommands = m_IconCommandSystem.CreateCommandBuffer();

            using NativeArray<Entity> previews = m_BuildingPreviewQuery.ToEntityArray(Allocator.Temp);
            using NativeArray<Entity> toolErrors = m_ToolErrorQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity toolError in toolErrors)
            {
                if (EntityManager.GetComponentData<ToolErrorData>(toolError).m_Error != ErrorType.NotEnoughMoney)
                {
                    continue;
                }

                foreach (Entity preview in previews)
                {
                    iconCommands.Remove(preview, toolError);
                }
            }
        }

        // Returns whether any cost is different from before.
        private bool UpdateCosts()
        {
            bool costChanged = false;

            using NativeArray<Entity> previews = m_BuildingPreviewQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity preview in previews)
            {
                Temp temp = EntityManager.GetComponentData<Temp>(preview);
                if (!PrivateProperty.IsBeingBulldozed(EntityManager, temp))
                {
                    continue;
                }

                int cost = GetCost(temp.m_Original);
                if (cost != temp.m_Cost)
                {
                    temp.m_Cost = cost;
                    EntityManager.SetComponentData(preview, temp);
                    costChanged = true;
                }
            }

            return costChanged;
        }

        private int GetCost(Entity building)
        {
            if (PricedMode == BulldozeMode.ImminentDomain)
            {
                return Mod.Settings.ImminentDomainFee;
            }

            int price = PropertyValuation.GetFairMarketPrice(
                EntityManager,
                building,
                m_EconomyQuery.GetSingleton<EconomyParameterData>(),
                m_TimeSettingsQuery.GetSingleton<TimeSettingsData>().m_DaysPerYear);

            return (int)Math.Round(price * (Mod.Settings.FairMarketPricePercent / 100.0));
        }
    }
}
