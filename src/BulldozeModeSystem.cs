using Game;
using Game.Input;
using Game.Tools;

namespace ImminentDomain
{
    // Tracks which mode applies to private buildings, from the default mode and whether the swap key is held.
    public partial class BulldozeModeSystem : GameSystemBase
    {
        private ToolSystem m_ToolSystem;
        private DefaultToolSystem m_DefaultToolSystem;
        private BulldozeToolSystem m_BulldozeToolSystem;
        private ProxyAction m_SwapModeAction;

        // Set while a demolition is awaiting confirmation, so the player can let go of the key to click.
        private bool m_IsLocked;

        // Set once the confirmed or cancelled demolition is handled, so the lock outlasts that frame.
        private bool m_IsLockExpiring;

        // The mode that applies to a building demolished right now.
        public BulldozeMode ActiveMode { get; private set; }

        // Whether the mod is enabled and the player is using any tool in a city, such as the bulldozer or a road.
        public bool IsUsingTool { get; private set; }

        // Whether the mod is enabled and the player is bulldozing in a city, as opposed to the editor.
        public bool IsBulldozing { get; private set; }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_DefaultToolSystem = World.GetOrCreateSystemManaged<DefaultToolSystem>();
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
            /*
                Building a road or a service building over zoned buildings demolishes them too,
                so every tool except the default selection tool can take property.
            */
            IsUsingTool = Mod.Settings.EnableMod
                && m_ToolSystem.actionMode.IsGame()
                && m_ToolSystem.activeTool != m_DefaultToolSystem;
            IsBulldozing = IsUsingTool && m_ToolSystem.activeTool == m_BulldozeToolSystem;
            m_SwapModeAction.shouldBeEnabled = IsUsingTool;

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
