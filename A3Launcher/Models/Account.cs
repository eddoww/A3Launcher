using System.Collections.Generic;
using System.Security;

namespace A3Launcher.Models
{
    /// <summary>
    /// Represents a user account with characters.
    /// </summary>
    public class Account
    {
        /// <summary>
        /// Gets or sets the account identifier.
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// Gets or sets the username for this account.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Gets or sets the encrypted password for this account.
        /// Note: Passwords should be encrypted using SecureString or similar.
        /// </summary>
        public string EncryptedPassword { get; set; }

        /// <summary>
        /// Gets or sets the list of characters associated with this account.
        /// </summary>
        public List<Character> Characters { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Account"/> class.
        /// </summary>
        public Account()
        {
            Characters = new List<Character>();
        }

        /// <summary>
        /// Returns a string representation of the account.
        /// </summary>
        public override string ToString()
        {
            return $"{Username} ({AccountId}) - {Characters.Count} character(s)";
        }
    }
}
