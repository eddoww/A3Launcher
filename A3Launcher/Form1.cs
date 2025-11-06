using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using A3Launcher.Models;
using A3Launcher.Services;

namespace A3Launcher
{
    /// <summary>
    /// The main form for the A3 Launcher application.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly SettingsService _settingsService;
        private readonly AccountService _accountService;
        private readonly LauncherService _launcherService;
        private readonly AuthenticationService _authService;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Initialize services
            _settingsService = new SettingsService();
            _accountService = new AccountService();
            _launcherService = new LauncherService(_settingsService);
            _authService = new AuthenticationService();

            webBrowser1.Hide();
        }

        /// <summary>
        /// Handles the form load event.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            txta3path.Text = _settingsService.A3ResPath;
        }

        /// <summary>
        /// Handles the add account button click.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            ShowAddAccountDialog();
        }

        /// <summary>
        /// Shows the add account dialog.
        /// </summary>
        private void ShowAddAccountDialog()
        {
            using (var dialog = new AddAccountForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    var account = new Account
                    {
                        AccountId = Guid.NewGuid().ToString(),
                        Username = dialog.AddAccountUserID.Text,
                        EncryptedPassword = dialog.AddAccountPassword.Text
                    };

                    _accountService.AddAccount(account);
                    RefreshAccountTree();
                }
            }
        }

        /// <summary>
        /// Handles the tree node click event to show character details.
        /// </summary>
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node?.Text != null && e.Node.Parent != null)
            {
                webBrowser1.Show();
                var url = _authService.GetCharacterViewUrl(e.Node.Text);
                webBrowser1.Navigate(url);
            }
        }

        /// <summary>
        /// Handles the set path button click.
        /// </summary>
        private void button4_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _settingsService.A3ResPath = dialog.SelectedPath;
                    txta3path.Text = dialog.SelectedPath;
                }
            }
        }

        /// <summary>
        /// Handles the play button click.
        /// </summary>
        private async void button1_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null || treeView1.SelectedNode.Parent == null)
            {
                MessageBox.Show("Please select a character to launch.", "No Character Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_launcherService.ValidateGamePath())
            {
                MessageBox.Show("Could not find moac.exe in the specified folder. Please set the correct path.",
                    "Game Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var character = new Character
            {
                Name = treeView1.SelectedNode.Text,
                AccountId = treeView1.SelectedNode.Parent.Name
            };

            var password = treeView1.SelectedNode.Parent.Tag as string;
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Account password not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_launcherService.LaunchGame(character, password))
            {
                MessageBox.Show("Game launched successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to launch the game. Please check your settings.",
                    "Launch Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the load account list button click.
        /// </summary>
        private void button5_Click(object sender, EventArgs e)
        {
            LoadAccountsFromFile();
        }

        /// <summary>
        /// Loads accounts from an XML file.
        /// </summary>
        private void LoadAccountsFromFile()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Open Account List";
                dialog.Filter = "XML Files (*.xml)|*.xml";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;

                    try
                    {
                        if (_accountService.LoadAccountsFromXml(dialog.FileName))
                        {
                            RefreshAccountTree();
                            MessageBox.Show("Accounts loaded successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to load accounts from the selected file.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading accounts: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                }
            }
        }

        /// <summary>
        /// Refreshes the account tree view with current account data.
        /// </summary>
        private void RefreshAccountTree()
        {
            treeView1.Nodes.Clear();

            foreach (var account in _accountService.Accounts)
            {
                var accountNode = new TreeNode(account.ToString())
                {
                    Name = account.AccountId,
                    Tag = account.EncryptedPassword
                };

                foreach (var character in account.Characters)
                {
                    var characterNode = new TreeNode(character.Name);
                    accountNode.Nodes.Add(characterNode);
                }

                treeView1.Nodes.Add(accountNode);
            }

            treeView1.ExpandAll();
        }
    }
}