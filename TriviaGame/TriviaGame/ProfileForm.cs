using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TriviaGame.Managers;
using TriviaGame.Models;
using TriviaGame.Forms;

namespace TriviaGame
{
    public partial class ProfileForm : Form
    {
        private ProfileManager profileManager;
        public ProfileForm()
        {
            InitializeComponent();
            profileManager = new ProfileManager();
            LoadProfiles();
        }
        private void LoadProfiles()
        {
            profilesComboBox.Items.Clear();
            List<Player> players = profileManager.GetPlayers();
            foreach (Player player in players)
            {
                profilesComboBox.Items.Add(player);
            }
            if (profilesComboBox.Items.Count > 0)
            {
                profilesComboBox.SelectedIndex = 0;
            }
        }

        private void createProfileButton_Click(object sender, EventArgs e)
        {
            String name = nameTextBox.Text.Trim();
            if (profileManager.CreatePlayer(name))
            {
                statusLabel.Text = "Profile created successfully!";
                statusLabel.ForeColor = Color.LimeGreen;
                LoadProfiles();
                nameTextBox.Clear();
            }
            else
            {
                statusLabel.Text = "Failed to create profile. Name may be invalid or already exists.";
                statusLabel.ForeColor = Color.Tomato;
            }
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Player selectedPlayer = profilesComboBox.SelectedItem as Player;

            if (selectedPlayer == null)
            {
                statusLabel.Text = "Please select a profile.";
                statusLabel.ForeColor = Color.Red;
                return;
            }

            using (MainMenuForm mainMenu = new MainMenuForm(selectedPlayer, profileManager))
            {
                this.Hide();
                mainMenu.ShowDialog();
            }

            if (!this.IsDisposed)
            {
                LoadProfiles();
                this.Show();
            }
        }
    }
}
