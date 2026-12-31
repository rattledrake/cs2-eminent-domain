using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace ImminentDomain
{
    // Decides which buildings have owners the city must deal with.
    public static class PrivateProperty
    {
        // Whether a building is zoned property still in use, rather than a city service, an extension or a ruin.
        public static bool IsPrivate(EntityManager entityManager, Entity building)
        {
            bool isBuilding = entityManager.HasComponent<Building>(building)
                && entityManager.HasComponent<PrefabRef>(building);
            if (!isBuilding)
            {
                return false;
            }

            Entity prefab = entityManager.GetComponentData<PrefabRef>(building).m_Prefab;
            bool isZoned = entityManager.HasComponent<SpawnableBuildingData>(prefab);
            bool isPartOfAnother = entityManager.HasComponent<Owner>(building);
            bool isOutOfUse = entityManager.HasComponent<Abandoned>(building)
                || entityManager.HasComponent<Condemned>(building)
                || entityManager.HasComponent<Destroyed>(building);

            return isZoned && !isPartOfAnother && !isOutOfUse;
        }

        // Whether a tool preview shows a private building about to be demolished.
        public static bool IsBeingBulldozed(EntityManager entityManager, Temp preview)
        {
            bool isDemolition = (preview.m_Flags & TempFlags.Delete) != 0
                && (preview.m_Flags & TempFlags.Cancel) == 0;

            return isDemolition && IsPrivate(entityManager, preview.m_Original);
        }

        // How many of the tool previews in a query are private buildings about to be demolished.
        public static int CountBeingBulldozed(EntityManager entityManager, EntityQuery previewQuery)
        {
            int count = 0;

            using NativeArray<Temp> previews = previewQuery.ToComponentDataArray<Temp>(Allocator.Temp);
            foreach (Temp preview in previews)
            {
                if (IsBeingBulldozed(entityManager, preview))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
