using System;
using Colossal.Serialization.Entities;
using Game;
using Game.City;
using Game.Simulation;
using Unity.Entities;
using Unity.Mathematics;

namespace ImminentDomain
{
    // Lowers happiness across the city after Imminent Domain is used, until people get over it.
    public partial class PublicAngerSystem : GameSystemBase, IDefaultSerializable, ISerializable
    {
        // How many in-game days it takes for the anger to halve.
        private const float kHalfLifeDays = 1f;

        // Anger this low has no visible effect, so it is treated as over.
        private const float kMinAnger = 0.05f;

        private const int kUpdateInterval = 256;
        private const int kSaveVersion = 1;

        private CitySystem m_CitySystem;

        // Happiness points the city is currently losing.
        public float Anger { get; private set; }

        // Matches how often the game recalculates city modifiers.
        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return kUpdateInterval;
        }

        // Angers the city over buildings that were just taken.
        public void AddTakenBuildings(int buildingCount)
        {
            Anger = CapAnger(Anger + buildingCount * Mod.Settings.ImminentDomainPenalty);
        }

        // Saves the anger with the city.
        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kSaveVersion);
            writer.Write(Anger);
        }

        // Restores the anger saved with the city.
        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int _);
            reader.Read(out float anger);
            Anger = CapAnger(math.max(anger, 0f));
        }

        // Starts a city that has no saved anger with none.
        public void SetDefaults(Context context)
        {
            Anger = 0f;
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_CitySystem = World.GetOrCreateSystemManaged<CitySystem>();
        }

        protected override void OnUpdate()
        {
            Anger = CapAnger(GetDecayedAnger());

            bool shouldApply = Mod.Settings.EnableMod && Anger > 0f && EntityManager.HasBuffer<CityModifier>(m_CitySystem.City);
            if (shouldApply)
            {
                ApplyAnger();
            }
        }

        private static float CapAnger(float anger)
        {
            return Mod.Settings.CapImminentDomainPenalty ? math.min(anger, Mod.Settings.ImminentDomainPenaltyCap) : anger;
        }

        private float GetDecayedAnger()
        {
            float elapsedDays = (float)kUpdateInterval / TimeSystem.kTicksPerDay;
            float anger = Anger * (float)Math.Pow(0.5, elapsedDays / kHalfLifeDays);

            return anger < kMinAnger ? 0f : anger;
        }

        private void ApplyAnger()
        {
            /*
                The game clears and rebuilds these modifiers itself, so this never adds up over time.
                Park pride is the only modifier that changes the wellbeing of every resident directly.
                Happiness is the average of wellbeing and health, so wellbeing has to drop twice as far.
            */
            DynamicBuffer<CityModifier> modifiers = EntityManager.GetBuffer<CityModifier>(m_CitySystem.City);
            int index = (int)CityModifierType.ParkPride;
            while (modifiers.Length <= index)
            {
                modifiers.Add(default);
            }

            CityModifier modifier = modifiers[index];
            modifier.m_Delta.x -= 2f * Anger;
            modifiers[index] = modifier;
        }
    }
}
