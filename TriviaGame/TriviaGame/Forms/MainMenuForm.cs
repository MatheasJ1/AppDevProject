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

namespace TriviaGame.Forms
{
    public partial class MainMenuForm : Form
    {
        private Player currentPlayer;
        private ProfileManager profileManager;
        public MainMenuForm()
        {
            InitializeComponent();
        }
        internal MainMenuForm(Player player, ProfileManager profileManager) : this()
        {
            this.currentPlayer = player;
            this.profileManager = profileManager;
            welcomeLabel.Text = $"Welcome, {currentPlayer.Name}!";
            highScoreLabel.Text = currentPlayer.HighScore.ToString();
        }

        private void changeProfileButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit?",
        "Exit Game",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void scoreboardButton_Click(object sender, EventArgs e)
        {
            using (ScoreboardForm scoreboard = new ScoreboardForm(profileManager))
            {
                this.Hide();
                scoreboard.ShowDialog();
                this.Show();
            }
        }

        private void startGameButton_Click(object sender, EventArgs e)
        {
            using (GameForm gameForm = new GameForm(currentPlayer, profileManager))
            {
                this.Hide();
                gameForm.ShowDialog();
                this.Show();

            }
            highScoreLabel.Text = currentPlayer.HighScore.ToString();
        }
    }
}
