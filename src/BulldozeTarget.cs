using Unity.Entities;

namespace ImminentDomain
{
    // A private building the bulldozer is about to demolish.
    public struct BulldozeTarget
    {
        // The tool preview that shows the demolition and carries its cost.
        public Entity m_Preview;

        // The building itself.
        public Entity m_Building;
    }
}
