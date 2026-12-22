using System;
using Game.Buildings;
using Game.Net;
using Game.Prefabs;
using Unity.Entities;
using AreaType = Game.Zones.AreaType;

namespace ImminentDomain
{
    // Works out what a private building is worth to its owners.
    public static class PropertyValuation
    {
        // Keeps the price of several buildings together well within the range of an int.
        private const double kMaxPrice = 500_000_000;

        // One year of rent multiplied by the building's level.
        public static int GetFairMarketPrice(
            EntityManager entityManager,
            Entity building,
            EconomyParameterData economy,
            int daysPerYear)
        {
            Entity prefab = entityManager.GetComponentData<PrefabRef>(building).m_Prefab;
            int level = entityManager.GetComponentData<SpawnableBuildingData>(prefab).m_Level;
            double yearlyRent = (double)GetDailyRent(entityManager, building, prefab, economy) * daysPerYear;

            return (int)Math.Min(kMaxPrice, yearlyRent * level);
        }

        // Rent for every unit, let or not, or the building's upkeep when it has no rent.
        private static int GetDailyRent(
            EntityManager entityManager,
            Entity building,
            Entity prefab,
            EconomyParameterData economy)
        {
            int rent = 0;

            bool canHaveRent = entityManager.HasComponent<BuildingPropertyData>(prefab)
                && entityManager.HasComponent<BuildingData>(prefab);
            if (canHaveRent)
            {
                BuildingPropertyData property = entityManager.GetComponentData<BuildingPropertyData>(prefab);
                float landValue = GetLandValue(entityManager, building);

                rent = property.CountProperties() * GetDailyRentPerUnit(entityManager, prefab, property, landValue, economy);
            }

            bool shouldUseUpkeep = rent <= 0 && entityManager.HasComponent<ConsumptionData>(prefab);

            return shouldUseUpkeep ? entityManager.GetComponentData<ConsumptionData>(prefab).m_Upkeep : rent;
        }

        // The asking rent for one home or business, let or not.
        private static int GetDailyRentPerUnit(
            EntityManager entityManager,
            Entity prefab,
            BuildingPropertyData property,
            float landValue,
            EconomyParameterData economy)
        {
            if (property.CountProperties() <= 0)
            {
                return 0;
            }

            BuildingData buildingData = entityManager.GetComponentData<BuildingData>(prefab);
            SpawnableBuildingData spawnable = entityManager.GetComponentData<SpawnableBuildingData>(prefab);
            Entity zone = spawnable.m_ZonePrefab;

            AreaType areaType = entityManager.HasComponent<ZoneData>(zone)
                ? entityManager.GetComponentData<ZoneData>(zone).m_AreaType
                : AreaType.None;
            bool ignoresLandValue = entityManager.HasComponent<ZonePropertiesData>(zone)
                && entityManager.GetComponentData<ZonePropertiesData>(zone).m_IgnoreLandValue;

            return PropertyUtils.GetRentPricePerRenter(
                property,
                spawnable.m_Level,
                buildingData.m_LotSize.x * buildingData.m_LotSize.y,
                landValue,
                areaType,
                ref economy,
                ignoresLandValue);
        }

        // Land value belongs to the road a building is connected to.
        private static float GetLandValue(EntityManager entityManager, Entity building)
        {
            Entity road = entityManager.GetComponentData<Building>(building).m_RoadEdge;

            return entityManager.HasComponent<LandValue>(road)
                ? entityManager.GetComponentData<LandValue>(road).m_LandValue
                : 0f;
        }
    }
}
