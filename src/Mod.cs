using System.Reflection;
using Colossal.IO.AssetDatabase;
using Colossal.Localization;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Game.Simulation;
using Game.Tools;

namespace ImminentDomain
{
    // Entry point the game loads the mod through.
    public class Mod : IMod
    {
        // Writes to the mod's own file in the game's Logs folder.
        public static ILog log = LogManager.GetLogger(nameof(ImminentDomain)).SetShowsErrorsInUI(false);

        // The mod's version, as set in the csproj.
        public static string Version { get; } = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

        // The player's settings, available once the mod has loaded.
        public static Setting Settings { get; private set; }

        // Called once at game startup, where systems get registered.
        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info($"{nameof(OnLoad)}; version:{Version}");

            Settings = new Setting(this);
            Settings.RegisterInOptionsUI();
            RegisterLocalization();
            Settings.RegisterKeyBindings();
            AssetDatabase.global.LoadSettings(nameof(ImminentDomain), Settings, new Setting(this));

            updateSystem.UpdateAt<BulldozeModeSystem>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateBefore<BulldozeTargetSystem, BulldozeCostSystem>(SystemUpdatePhase.ModificationEnd);
            updateSystem.UpdateBefore<BulldozeCostSystem, ValidationSystem>(SystemUpdatePhase.ModificationEnd);
            updateSystem.UpdateBefore<BulldozeTargetSystem, BulldozeCostSystem>(SystemUpdatePhase.ApplyTool);
            updateSystem.UpdateBefore<BulldozeCostSystem, TakenBuildingSystem>(SystemUpdatePhase.ApplyTool);
            updateSystem.UpdateBefore<TakenBuildingSystem, ToolApplySystem>(SystemUpdatePhase.ApplyTool);
            updateSystem.UpdateAfter<FairMarketFeedbackSystem, ToolFeedbackSystem>(SystemUpdatePhase.PostTool);
            updateSystem.UpdateAfter<PublicAngerSystem, CityModifierUpdateSystem>(SystemUpdatePhase.GameSimulation);
            updateSystem.UpdateAt<BulldozeModeTooltipSystem>(SystemUpdatePhase.UITooltip);
            updateSystem.UpdateAfter<PriceBreakdownTooltipSystem, BulldozeModeTooltipSystem>(SystemUpdatePhase.UITooltip);
        }

        // Called when the game shuts down or unloads the mod.
        public void OnDispose()
        {
            log.Info(nameof(OnDispose));

            // Kept in memory, since systems can still read it while the game shuts down.
            Settings?.UnregisterInOptionsUI();
        }

        private void RegisterLocalization()
        {
            LocalizationManager localization = GameManager.instance.localizationManager;
            localization.AddSource("en-US", new LocaleEN(Settings));
            localization.AddSource("de-DE", new LocaleDE(Settings));
            localization.AddSource("es-ES", new LocaleES(Settings));
            localization.AddSource("fr-FR", new LocaleFR(Settings));
            localization.AddSource("it-IT", new LocaleIT(Settings));
            localization.AddSource("ja-JP", new LocaleJA(Settings));
            localization.AddSource("ko-KR", new LocaleKO(Settings));
            localization.AddSource("pl-PL", new LocalePL(Settings));
            localization.AddSource("pt-BR", new LocalePTBR(Settings));
            localization.AddSource("ru-RU", new LocaleRU(Settings));
            localization.AddSource("zh-HANS", new LocaleZHHANS(Settings));
            localization.AddSource("zh-HANT", new LocaleZHHANT(Settings));
        }
    }
}
