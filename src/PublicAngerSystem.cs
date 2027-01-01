using System;
using Colossal.Serialization.Entities;
using Game;
using Game.City;
using Game.Simulation;
using Unity.Entities;
using Unity.Mathematics;

namespace ImminentDomain
{
    // Shifts happiness across the city after private buildings are taken or bought generously, until people move on.
    public partial class PublicAngerSystem : GameSystemBase, IDefaultSerializable, ISerializable
    {
        // How many in-game days it takes for anger or goodwill to halve at 100% decay speed.
        private const float kHalfLifeDays = 1f;

        // The slowest decay speed honored, so a hand-edited settings file can't stop moods from fading.
        private const int kMinDecaySpeedPercent = 25;

        // A mood this weak has no visible effect, so it is treated as over.
        private const float kMinMood = 0.05f;

        private const int kUpdateInterval = 256;

        // Written first, so a later change to what is saved can tell older saves apart.
        private const int kSaveVersion = 1;

        private CitySystem m_CitySystem;

        // Happiness points the city is currently losing.
        public float Anger { get; private set; }

        // Happiness points the city is currently gaining.
        public float Goodwill { get; private set; }

        // Matches how often the game recalculates city modifiers.
        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return kUpdateInterval;
        }

        // Angers the city over buildings that were just taken, using up any goodwill first.
        public void AddTakenBuildings(int buildingCount)
        {
            float penalty = buildingCount * Mod.Settings.ImminentDomainPenalty;
            float forgiven = math.min(Goodwill, penalty);

            Goodwill -= forgiven;
            Anger = CapAnger(Anger + penalty - forgiven);
        }

        // Pleases the city over buildings that were just bought for more than they are worth, easing any anger first.
        public void AddGenerousPurchases(int buildingCount)
        {
            float bonus = buildingCount * Mod.Settings.GenerousOfferBonus;
            float forgiven = math.min(Anger, bonus);

            Anger -= forgiven;
            Goodwill = CapGoodwill(Goodwill + bonus - forgiven);
        }

        // Saves the city's mood with the city.
        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kSaveVersion);
            writer.Write(Anger);
            writer.Write(Goodwill);
        }

        // Restores the city's mood saved with the city.
        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int _);
            reader.Read(out float anger);
            reader.Read(out float goodwill);

            Anger = CapAnger(math.max(anger, 0f));
            Goodwill = CapGoodwill(math.max(goodwill, 0f));
        }

        // Starts a city that has no saved mood with none.
        public void SetDefaults(Context context)
        {
            Anger = 0f;
            Goodwill = 0f;
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_CitySystem = World.GetOrCreateSystemManaged<CitySystem>();
        }

        protected override void OnUpdate()
        {
            Anger = CapAnger(GetDecayedMood(Anger, Mod.Settings.ImminentDomainPenaltyDecaySpeed));
            Goodwill = CapGoodwill(GetDecayedMood(Goodwill, Mod.Settings.GenerousOfferBonusDecaySpeed));

            bool hasMood = Anger > 0f || Goodwill > 0f;
            bool shouldApply = Mod.Settings.EnableMod && hasMood && EntityManager.HasBuffer<CityModifier>(m_CitySystem.City);
            if (shouldApply)
            {
                ApplyMood();
            }
        }

        private static float CapAnger(float anger)
        {
            return Mod.Settings.CapImminentDomainPenalty ? math.min(anger, Mod.Settings.ImminentDomainPenaltyCap) : anger;
        }

        private static float CapGoodwill(float goodwill)
        {
            return Mod.Settings.CapGenerousOfferBonus ? math.min(goodwill, Mod.Settings.GenerousOfferBonusCap) : goodwill;
        }

        private static float GetDecayedMood(float mood, int decaySpeedPercent)
        {
            float elapsedDays = (float)kUpdateInterval / TimeSystem.kTicksPerDay;
            float halfLifeDays = kHalfLifeDays * 100f / math.max(decaySpeedPercent, kMinDecaySpeedPercent);
            float decayed = mood * (float)Math.Pow(0.5, elapsedDays / halfLifeDays);

            return decayed < kMinMood ? 0f : decayed;
        }

        private void ApplyMood()
        {
            /*
                The game clears and rebuilds these modifiers itself, so this never adds up over time.
                Park pride is the only modifier that changes the wellbeing of every resident by the same amount.
                Happiness is the average of wellbeing and health, so wellbeing has to move twice as far.
                The game works out and caps its own park pride first, so the mod's caps never touch it.
            */
            DynamicBuffer<CityModifier> modifiers = EntityManager.GetBuffer<CityModifier>(m_CitySystem.City);
            int index = (int)CityModifierType.ParkPride;
            while (modifiers.Length <= index)
            {
                modifiers.Add(default);
            }

            CityModifier modifier = modifiers[index];
            modifier.m_Delta.x += 2f * (Goodwill - Anger);
            modifiers[index] = modifier;
        }
    }
}
