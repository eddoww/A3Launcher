namespace A3Launcher.Models
{
    /// <summary>
    /// Represents a game character belonging to an account.
    /// </summary>
    public class Character
    {
        /// <summary>
        /// Gets or sets the character name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the account this character belongs to.
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// Returns a string representation of the character.
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
