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
    public partial class GameOverForm : Form
    {
        private Player currentPlayer;
        private ProfileManager profileManager;
        public GameOverForm()
        {
            InitializeComponent();
        }
        internal GameOverForm(Player player,
                      ProfileManager profileManager,
                      int finalScore,
                      string correctAnswer) : this()
        {
            this.currentPlayer = player;
            this.profileManager = profileManager;

            playerLabel.Text = $"Great effort, {player.Name}!";
            finalScoreLabel.Text = finalScore.ToString();
            correctAnswerLabel.Text = correctAnswer;

            if (correctAnswer == null)
            {
                titleLabel.Text = "YOU WIN!";
                playerLabel.Text = $"Congratulations, {player.Name}!";
                correctAnswerPanel.Visible = false;
            }
        }

        private void playAgainButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void scoreboardButton_Click(object sender, EventArgs e)
        {
            using(ScoreboardForm scoreboard = new ScoreboardForm(profileManager))
            {
                this.Hide();
                scoreboard.ShowDialog();
                this.Show();
            }
        }

        private void mainMenuButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
