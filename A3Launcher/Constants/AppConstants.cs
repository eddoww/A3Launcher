namespace A3Launcher.Constants
{
    /// <summary>
    /// Contains application-wide constants.
    /// </summary>
    public static class AppConstants
    {
        /// <summary>
        /// Base URL for A3Res website.
        /// </summary>
        public const string A3ResBaseUrl = "http://www.a3res.com";

        /// <summary>
        /// Account login URL.
        /// </summary>
        public const string AccountLoginUrl = "http://www.a3res.com/account/";

        /// <summary>
        /// Character view URL format (use with string.Format).
        /// </summary>
        public const string CharacterViewUrlFormat = "http://www.a3res.com/view/{0}/";

        /// <summary>
        /// Default executable name for the game.
        /// </summary>
        public const string GameExecutableName = "moac.exe";

        /// <summary>
        /// Username parameter name for login.
        /// </summary>
        public const string LoginUsernameParam = "userid";

        /// <summary>
        /// Password parameter name for login.
        /// </summary>
        public const string LoginPasswordParam = "userpassword";
    }
}
