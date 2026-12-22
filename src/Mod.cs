using System.Reflection;
using Colossal.Logging;
using Game;
using Game.Modding;

namespace ImminentDomain
{
    // Entry point the game loads the mod through.
    public class Mod : IMod
    {
        // Writes to the mod's own file in the game's Logs folder.
        public static ILog log = LogManager.GetLogger(nameof(ImminentDomain)).SetShowsErrorsInUI(false);

        // The mod's version, as set in the csproj.
        public static string Version => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

        // Called once at game startup, where systems get registered.
        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info($"{nameof(OnLoad)}; version:{Version}");
        }

        // Called when the game shuts down or unloads the mod.
        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
        }
    }
}
