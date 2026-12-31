using Game;
using Game.Input;
using Game.Tools;

namespace ImminentDomain
{
    // Tracks which mode the bulldozer is in, from the default mode and whether the swap key is held.
    public partial class BulldozeModeSystem : GameSystemBase
    {
        private ToolSystem m_ToolSystem;
        private BulldozeToolSystem m_BulldozeToolSystem;
        private ProxyAction m_SwapModeAction;

        // Set while a demolition is awaiting confirmation, so the player can let go of the key to click.
        private bool m_IsLocked;

        // Set once the confirmed or cancelled demolition is handled, so the lock outlasts that frame.
        private bool m_IsLockExpiring;

        // The mode that applies to a building bulldozed right now.
        public BulldozeMode ActiveMode { get; private set; }

        // Whether the mod is enabled and the player is bulldozing in a city, as opposed to the editor.
        public bool IsBulldozing { get; private set; }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_BulldozeToolSystem = World.GetOrCreateSystemManaged<BulldozeToolSystem>();
            m_SwapModeAction = Mod.Settings.GetAction(Setting.kSwapModeAction);

            m_BulldozeToolSystem.EventConfirmationRequested += OnConfirmationRequested;
        }

        protected override void OnDestroy()
        {
            m_BulldozeToolSystem.EventConfirmationRequested -= OnConfirmationRequested;

            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            IsBulldozing = Mod.Settings.EnableMod
                && m_ToolSystem.actionMode.IsGame()
                && m_ToolSystem.activeTool == m_BulldozeToolSystem;
            m_SwapModeAction.shouldBeEnabled = IsBulldozing;

            bool shouldUnlock = !IsBulldozing || m_IsLockExpiring;
            if (shouldUnlock)
            {
                m_IsLocked = false;
            }

            bool toolHasResponded = m_BulldozeToolSystem.applyMode != ApplyMode.None;
            m_IsLockExpiring = m_IsLocked && toolHasResponded;

            if (!m_IsLocked)
            {
                ActiveMode = GetMode(m_SwapModeAction.IsPressed());
            }
        }

        private void OnConfirmationRequested()
        {
            m_IsLocked = true;
            m_IsLockExpiring = false;
        }

        private static BulldozeMode GetMode(bool isSwapped)
        {
            bool isFairMarket = (Mod.Settings.DefaultMode == BulldozeMode.FairMarket) != isSwapped;

            return isFairMarket ? BulldozeMode.FairMarket : BulldozeMode.ImminentDomain;
        }
    }
}
