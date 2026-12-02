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
    public partial class ScoreboardForm : Form
        
    {
        private ProfileManager profileManager;
        public ScoreboardForm()
        {
            InitializeComponent();
        }
        internal ScoreboardForm(ProfileManager profileManager) : this()
        {
            this.profileManager = profileManager;
            LoadScoreboard();
        }
        private void LoadScoreboard()
        {
            scoreboardDataGridView.Rows.Clear();
            scoreboardDataGridView.Columns.Clear();

            scoreboardDataGridView.Columns.Add("Rank", "Rank");
            scoreboardDataGridView.Columns.Add("Player", "Player");
            scoreboardDataGridView.Columns.Add("HighScore", "High Score");
            foreach (DataGridViewColumn column in scoreboardDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            List<Player> players = profileManager.GetScoreboard();

            int rank = 1;

            foreach (Player player in players)
            {
                scoreboardDataGridView.Rows.Add(
                    rank,
                    player.Name,
                    player.HighScore);

                rank++;
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
