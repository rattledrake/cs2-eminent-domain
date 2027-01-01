using System;
using Colossal.Entities;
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

        // One year of rent for every unit, or of the building's upkeep when it has no rent.
        public static int GetFairMarketPrice(
            EntityManager entityManager,
            Entity building,
            EconomyParameterData economy,
            int daysPerYear)
        {
            Entity prefab = entityManager.GetComponentData<PrefabRef>(building).m_Prefab;
            int dailyRent = GetDailyRent(entityManager, building, prefab, economy);

            if (dailyRent <= 0 && entityManager.TryGetComponent(prefab, out ConsumptionData consumption))
            {
                dailyRent = consumption.m_Upkeep;
            }

            return (int)Math.Min(kMaxPrice, (double)dailyRent * daysPerYear);
        }

        // Rent for every home or business, let or not.
        private static int GetDailyRent(
            EntityManager entityManager,
            Entity building,
            Entity prefab,
            EconomyParameterData economy)
        {
            if (!entityManager.TryGetComponent(prefab, out BuildingPropertyData property)
                || !entityManager.TryGetComponent(prefab, out BuildingData buildingData))
            {
                return 0;
            }

            int units = property.CountProperties();
            if (units <= 0)
            {
                return 0;
            }

            SpawnableBuildingData spawnable = entityManager.GetComponentData<SpawnableBuildingData>(prefab);
            Entity zone = spawnable.m_ZonePrefab;
            AreaType areaType = entityManager.TryGetComponent(zone, out ZoneData zoneData)
                ? zoneData.m_AreaType
                : AreaType.None;
            bool ignoresLandValue = entityManager.TryGetComponent(zone, out ZonePropertiesData zoneProperties)
                && zoneProperties.m_IgnoreLandValue;

            int rentPerUnit = PropertyUtils.GetRentPricePerRenter(
                property,
                spawnable.m_Level,
                buildingData.m_LotSize.x * buildingData.m_LotSize.y,
                GetLandValue(entityManager, building),
                areaType,
                ref economy,
                ignoresLandValue);

            return units * rentPerUnit;
        }

        // Land value belongs to the road a building is connected to.
        private static float GetLandValue(EntityManager entityManager, Entity building)
        {
            Entity road = entityManager.GetComponentData<Building>(building).m_RoadEdge;

            return entityManager.TryGetComponent(road, out LandValue landValue) ? landValue.m_LandValue : 0f;
        }
    }
}
