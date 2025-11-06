using System;
using System.Collections.Specialized;
using System.Net;
using System.Threading.Tasks;
using A3Launcher.Constants;

namespace A3Launcher.Services
{
    /// <summary>
    /// Handles authentication with the A3Res service.
    /// </summary>
    public class AuthenticationService
    {
        private readonly CookieAwareWebClient _webClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationService"/> class.
        /// </summary>
        public AuthenticationService()
        {
            _webClient = new CookieAwareWebClient();
        }

        /// <summary>
        /// Logs in to the A3Res service.
        /// </summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password.</param>
        /// <returns>True if login was successful, false otherwise.</returns>
        public async Task<bool> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.", nameof(username));
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty.", nameof(password));
            }

            try
            {
                var loginData = new NameValueCollection
                {
                    { AppConstants.LoginUsernameParam, username },
                    { AppConstants.LoginPasswordParam, password }
                };

                return await _webClient.LoginAsync(AppConstants.AccountLoginUrl, loginData);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the character view URL for a specific character.
        /// </summary>
        /// <param name="characterName">The character name.</param>
        /// <returns>The character view URL.</returns>
        public string GetCharacterViewUrl(string characterName)
        {
            if (string.IsNullOrWhiteSpace(characterName))
            {
                return string.Empty;
            }

            return string.Format(AppConstants.CharacterViewUrlFormat, characterName);
        }
    }
}
