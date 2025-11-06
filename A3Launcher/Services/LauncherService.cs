using System;
using System.Diagnostics;
using System.IO;
using A3Launcher.Constants;
using A3Launcher.Models;

namespace A3Launcher.Services
{
    /// <summary>
    /// Handles game launching operations.
    /// </summary>
    public class LauncherService
    {
        private readonly SettingsService _settingsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LauncherService"/> class.
        /// </summary>
        public LauncherService(SettingsService settingsService)
        {
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        }

        /// <summary>
        /// Launches the game with the specified character and account.
        /// </summary>
        /// <param name="character">The character to launch with.</param>
        /// <param name="password">The account password.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool LaunchGame(Character character, string password)
        {
            if (character == null)
            {
                throw new ArgumentNullException(nameof(character));
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty.", nameof(password));
            }

            var gamePath = _settingsService.A3ResPath;
            if (string.IsNullOrWhiteSpace(gamePath))
            {
                return false;
            }

            var executablePath = Path.Combine(gamePath, AppConstants.GameExecutableName);
            if (!File.Exists(executablePath))
            {
                return false;
            }

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    WorkingDirectory = gamePath,
                    FileName = AppConstants.GameExecutableName,
                    Arguments = $"-u {character.Name} -p {password}",
                    UseShellExecute = false
                };

                Process.Start(startInfo);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Validates that the game path is correctly configured.
        /// </summary>
        /// <returns>True if the game executable exists, false otherwise.</returns>
        public bool ValidateGamePath()
        {
            var gamePath = _settingsService.A3ResPath;
            if (string.IsNullOrWhiteSpace(gamePath))
            {
                return false;
            }

            var executablePath = Path.Combine(gamePath, AppConstants.GameExecutableName);
            return File.Exists(executablePath);
        }
    }
}
