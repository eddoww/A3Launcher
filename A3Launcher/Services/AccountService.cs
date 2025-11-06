using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using A3Launcher.Models;

namespace A3Launcher.Services
{
    /// <summary>
    /// Manages account and character data.
    /// </summary>
    public class AccountService
    {
        /// <summary>
        /// Gets the list of accounts.
        /// </summary>
        public List<Account> Accounts { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountService"/> class.
        /// </summary>
        public AccountService()
        {
            Accounts = new List<Account>();
        }

        /// <summary>
        /// Loads accounts from an XML file.
        /// </summary>
        /// <param name="filePath">Path to the XML file.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool LoadAccountsFromXml(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                var doc = XDocument.Load(filePath);
                Accounts.Clear();

                foreach (var accountElement in doc.Descendants("Account"))
                {
                    var account = new Account
                    {
                        AccountId = accountElement.Attribute("id")?.Value ?? string.Empty,
                        Username = accountElement.Attribute("username")?.Value ?? string.Empty,
                        EncryptedPassword = accountElement.Attribute("password")?.Value ?? string.Empty
                    };

                    foreach (var characterElement in accountElement.Descendants("Character"))
                    {
                        var character = new Character
                        {
                            Name = characterElement.Attribute("name")?.Value ?? string.Empty,
                            AccountId = account.AccountId
                        };
                        account.Characters.Add(character);
                    }

                    Accounts.Add(account);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Saves accounts to an XML file.
        /// </summary>
        /// <param name="filePath">Path to the XML file.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool SaveAccountsToXml(string filePath)
        {
            try
            {
                var doc = new XDocument(
                    new XElement("Accounts",
                        Accounts.Select(account =>
                            new XElement("Account",
                                new XAttribute("id", account.AccountId),
                                new XAttribute("username", account.Username),
                                new XAttribute("password", account.EncryptedPassword),
                                account.Characters.Select(character =>
                                    new XElement("Character",
                                        new XAttribute("name", character.Name)
                                    )
                                )
                            )
                        )
                    )
                );

                doc.Save(filePath);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Adds a new account.
        /// </summary>
        public void AddAccount(Account account)
        {
            if (account != null && !string.IsNullOrWhiteSpace(account.Username))
            {
                Accounts.Add(account);
            }
        }

        /// <summary>
        /// Removes an account.
        /// </summary>
        public void RemoveAccount(Account account)
        {
            if (account != null)
            {
                Accounts.Remove(account);
            }
        }

        /// <summary>
        /// Gets an account by username.
        /// </summary>
        public Account GetAccountByUsername(string username)
        {
            return Accounts.FirstOrDefault(a =>
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}
