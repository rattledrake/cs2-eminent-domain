using System;
using Game;
using Game.Common;
using Game.Notifications;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Sets what demolishing a private building costs, which the game then shows, checks and charges.
    public partial class BulldozeCostSystem : GameSystemBase
    {
        private ToolSystem m_ToolSystem;
        private BulldozeTargetSystem m_BulldozeTargetSystem;
        private IconCommandSystem m_IconCommandSystem;
        private EntityQuery m_PreviewQuery;
        private EntityQuery m_UnchangedPreviewQuery;
        private EntityQuery m_ToolErrorQuery;

        // A preview of our own that carries the price of every building being built over.
        private Entity m_BuiltOverCostPreview;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_BulldozeTargetSystem = World.GetOrCreateSystemManaged<BulldozeTargetSystem>();
            m_IconCommandSystem = World.GetOrCreateSystemManaged<IconCommandSystem>();
            m_PreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.Exclude<Deleted>());
            m_UnchangedPreviewQuery = GetEntityQuery(
                ComponentType.ReadOnly<Temp>(),
                ComponentType.Exclude<Updated>(),
                ComponentType.Exclude<Deleted>());
            m_ToolErrorQuery = GetEntityQuery(
                ComponentType.ReadOnly<ToolErrorData>(),
                ComponentType.ReadOnly<NotificationIconData>());
        }

        protected override void OnUpdate()
        {
            /*
                The game clears every preview when the tool's preview changes, ours included.
            */
            bool hasCostPreview = EntityManager.Exists(m_BuiltOverCostPreview)
                && !EntityManager.HasComponent<Deleted>(m_BuiltOverCostPreview);
            if (!hasCostPreview)
            {
                m_BuiltOverCostPreview = Entity.Null;
            }

            NativeArray<BulldozeTarget>.ReadOnly targets = m_BulldozeTargetSystem.Targets;
            if (targets.Length == 0 && !hasCostPreview)
            {
                return;
            }

            bool costChanged = false;
            bool isBuildingOver = false;
            int builtOverCost = 0;
            foreach (BulldozeTarget target in targets)
            {
                int cost = GetCost(target);
                if (target.m_Preview == Entity.Null)
                {
                    isBuildingOver = true;
                    builtOverCost += cost;
                }
                else
                {
                    costChanged |= SetCost(target.m_Preview, cost);
                }
            }

            costChanged |= SetBuiltOverCost(isBuildingOver, builtOverCost);

            /*
                The game only checks whether the city can afford previews that were updated this frame.
                When that check passes, it unblocks the demolition but leaves an earlier warning on screen.
                While the tool is applied, the check has already been made.
            */
            bool shouldRecheck = costChanged && m_ToolSystem.applyMode != ApplyMode.Apply;
            if (shouldRecheck)
            {
                ClearMoneyWarnings();
                EntityManager.AddComponent<Updated>(m_UnchangedPreviewQuery);
            }
        }

        // Keeps a preview carrying the price of built-over buildings only while there are some, and returns whether it changed.
        private bool SetBuiltOverCost(bool isBuildingOver, int cost)
        {
            if (!isBuildingOver)
            {
                if (m_BuiltOverCostPreview == Entity.Null)
                {
                    return false;
                }

                EntityManager.DestroyEntity(m_BuiltOverCostPreview);
                m_BuiltOverCostPreview = Entity.Null;

                return true;
            }

            if (m_BuiltOverCostPreview == Entity.Null)
            {
                m_BuiltOverCostPreview = CreateCostPreview();
            }

            return SetCost(m_BuiltOverCostPreview, cost);
        }

        private Entity CreateCostPreview()
        {
            /*
                The game demolishes built-over buildings without a preview of their own, and it only shows,
                checks and charges costs that are on previews.
                Adding their price to the road's preview would also count it as what the road cost,
                which the game refunds in full if the road is bulldozed soon after.
                The preview is marked as a demolition, since the price at the cursor leaves out unmarked ones.
            */
            Entity preview = EntityManager.CreateEntity();
            EntityManager.AddComponentData(preview, new Temp { m_Flags = TempFlags.Delete });

            return preview;
        }

        // Removes every "not enough money" warning, which the game adds back if it still applies.
        private void ClearMoneyWarnings()
        {
            IconCommandBuffer iconCommands = m_IconCommandSystem.CreateCommandBuffer();

            using NativeArray<Entity> previews = m_PreviewQuery.ToEntityArray(Allocator.Temp);
            using NativeArray<Temp> temps = m_PreviewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            using NativeArray<Entity> toolErrors = m_ToolErrorQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity toolError in toolErrors)
            {
                if (EntityManager.GetComponentData<ToolErrorData>(toolError).m_Error != ErrorType.NotEnoughMoney)
                {
                    continue;
                }

                for (int i = 0; i < previews.Length; i++)
                {
                    // Only previews that cost money can carry the warning.
                    if (temps[i].m_Cost > 0)
                    {
                        iconCommands.Remove(previews[i], toolError);
                    }
                }
            }
        }

        // Returns whether the cost is different from before.
        private bool SetCost(Entity preview, int cost)
        {
            Temp temp = EntityManager.GetComponentData<Temp>(preview);
            if (cost == temp.m_Cost)
            {
                return false;
            }

            temp.m_Cost = cost;
            EntityManager.SetComponentData(preview, temp);

            return true;
        }

        private int GetCost(BulldozeTarget target)
        {
            int percent = m_BulldozeTargetSystem.Mode == BulldozeMode.ImminentDomain
                ? Mod.Settings.ImminentDomainPricePercent
                : Mod.Settings.FairMarketPricePercent;

            return (int)Math.Round(target.m_FairMarketPrice * (percent / 100.0));
        }
    }
}
