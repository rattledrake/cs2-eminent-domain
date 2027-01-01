using Colossal.Entities;
using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using Unity.Entities;

namespace ImminentDomain
{
    // Decides which buildings have owners the city must deal with.
    public static class PrivateProperty
    {
        // Whether a building is zoned property still in use, rather than a city service, an extension or a ruin.
        public static bool IsPrivate(EntityManager entityManager, Entity building)
        {
            bool isZonedBuilding = entityManager.HasComponent<Building>(building)
                && entityManager.TryGetComponent(building, out PrefabRef prefabRef)
                && entityManager.HasComponent<SpawnableBuildingData>(prefabRef.m_Prefab);
            if (!isZonedBuilding)
            {
                return false;
            }

            bool isPartOfAnother = entityManager.HasComponent<Owner>(building);
            bool isOutOfUse = entityManager.HasComponent<Abandoned>(building)
                || entityManager.HasComponent<Condemned>(building)
                || entityManager.HasComponent<Destroyed>(building);

            return !isPartOfAnother && !isOutOfUse;
        }

        // Whether a tool preview shows a private building about to be demolished.
        public static bool IsBeingBulldozed(EntityManager entityManager, Temp preview)
        {
            bool isDemolition = (preview.m_Flags & TempFlags.Delete) != 0
                && (preview.m_Flags & TempFlags.Cancel) == 0;

            return isDemolition && IsPrivate(entityManager, preview.m_Original);
        }
    }
}
