using BepInEx.Configuration;
using TeamCherry.Localization;

namespace LongerFleaBrew.Settings
{
    public static class ConfigSettings
    {
        /// <summary>
        /// Flea Brew Duration
        /// </summary>
        public static ConfigEntry<float> duration;

        /// <summary>
        /// By default, Flea Brew lasts 10 seconds
        /// </summary>
        public static float defaultDuration = 10;

        /// <summary>
        /// Initializes the settings
        /// </summary>
        /// <param name="config"></param>
        public static void Initialize(ConfigFile config)
        {
            // Bind set methods to Config
            LocalisedString name = new LocalisedString($"Mods.{LongerFleaBrew.Id}", "NAME");
            LocalisedString description = new LocalisedString($"Mods.{LongerFleaBrew.Id}", "DESC");
            if (name.Exists &&
                description.Exists)
            {
                duration = config.Bind("Modifier", name, defaultDuration, description);
            }
            else
            {
                duration = config.Bind("Modifier", "NAME", defaultDuration, "DESC");
            }
        }
    }
}