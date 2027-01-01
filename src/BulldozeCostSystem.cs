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
        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private IconCommandSystem m_IconCommandSystem;
        private EntityQuery m_BuildingPreviewQuery;
        private EntityQuery m_UnchangedPreviewQuery;
        private EntityQuery m_ToolErrorQuery;
        private EntityQuery m_EconomyQuery;
        private EntityQuery m_TimeSettingsQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();
            m_IconCommandSystem = World.GetOrCreateSystemManaged<IconCommandSystem>();
            m_BuildingPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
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

            RequireForUpdate(m_EconomyQuery);
            RequireForUpdate(m_TimeSettingsQuery);
        }

        protected override void OnUpdate()
        {
            /*
                The game only checks whether the city can afford previews that were updated this frame.
                When that check passes, it unblocks the demolition but leaves an earlier warning on screen.
            */
            if (m_BulldozeTargetSystem.Targets.Length == 0)
            {
                return;
            }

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
            EconomyParameterData economy = m_EconomyQuery.GetSingleton<EconomyParameterData>();
            int daysPerYear = m_TimeSettingsQuery.GetSingleton<TimeSettingsData>().m_DaysPerYear;

            foreach (BulldozeTarget target in m_BulldozeTargetSystem.Targets)
            {
                Temp temp = EntityManager.GetComponentData<Temp>(target.m_Preview);
                int cost = GetCost(target.m_Building, economy, daysPerYear);
                if (cost != temp.m_Cost)
                {
                    temp.m_Cost = cost;
                    EntityManager.SetComponentData(target.m_Preview, temp);
                    costChanged = true;
                }
            }

            return costChanged;
        }

        private int GetCost(Entity building, EconomyParameterData economy, int daysPerYear)
        {
            if (m_BulldozeTargetSystem.Mode == BulldozeMode.ImminentDomain)
            {
                return Mod.Settings.ImminentDomainFee;
            }

            int price = PropertyValuation.GetFairMarketPrice(EntityManager, building, economy, daysPerYear);

            return (int)Math.Round(price * (Mod.Settings.FairMarketPricePercent / 100.0));
        }
    }
}
