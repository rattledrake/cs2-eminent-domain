using Unity.Entities;

namespace ImminentDomain
{
    // A private building about to be demolished, by the bulldozer or by building over it.
    public struct BulldozeTarget
    {
        // The tool preview that shows the demolition and carries its cost, or none for a building that is built over.
        public Entity m_Preview;

        // The building itself.
        public Entity m_Building;

        // What the building is worth to its owners, before the player's price scale.
        public int m_FairMarketPrice;
    }
}
