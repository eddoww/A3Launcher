using A3Launcher.Properties;

namespace A3Launcher.Services
{
    /// <summary>
    /// Provides access to application settings.
    /// </summary>
    public class SettingsService
    {
        private const string A3ResPathKey = "a3res_path";

        /// <summary>
        /// Gets or sets the path to the A3Res installation directory.
        /// </summary>
        public string A3ResPath
        {
            get => GetSetting(A3ResPathKey);
            set => SetSetting(A3ResPathKey, value);
        }

        /// <summary>
        /// Gets a setting value by key.
        /// </summary>
        private string GetSetting(string key)
        {
            return Settings.Default[key] as string ?? string.Empty;
        }

        /// <summary>
        /// Sets a setting value and saves it.
        /// </summary>
        private void SetSetting(string key, string value)
        {
            Settings.Default[key] = value;
            Settings.Default.Save();
        }
    }
}
