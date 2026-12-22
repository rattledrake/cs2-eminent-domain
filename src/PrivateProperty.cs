using Game.Buildings;
using Game.Common;
using Game.Prefabs;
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
    }
}
