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
using
    TriviaGame.Models;

namespace TriviaGame.Forms
{
    
    public partial class GameForm : Form
    {
        private Player currentPlayer;
        private ProfileManager profileManager;
        private GameManager gameManager;
        public GameForm()
        {
            InitializeComponent();
            answerTextBox.AutoSize = false;
            answerTextBox.Multiline = false;
            answerTextBox.Height = 42;
        }
        internal GameForm(Player player, ProfileManager profileManager) : this()
        {
            this.currentPlayer = player;
            this.profileManager = profileManager;

            gameManager = new GameManager();

            playerNameLabel.Text = currentPlayer.Name;

            gameManager.StartGame();

            DisplayQuestion();
        }
        private void DisplayQuestion()
        {
            if (gameManager.IsGameOver)
            {
                questionLabel.Text = "No questions available.";
                answerTextBox.Enabled = false;
                submitAnswerButton.Enabled = false;
                quitGameButton.Text = "Main Menu";
                return;
            }

            questionLabel.Text = gameManager.CurrentQuestion.QuestionText;
            questionTitleLabel.Text = $"QUESTION {gameManager.Score + 1}";
            scoreLabel.Text = gameManager.Score.ToString();

            answerTextBox.Clear();
            answerTextBox.Focus();
        }

        private void quitGameButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to quit this game?",
        "Quit Game",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void submitAnswerButton_Click(object sender, EventArgs e)
        {
            if (gameManager.IsGameOver)
            {
                return;
            }

            string answer = answerTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(answer))
            {
                answerLabel.Text = "Please enter an answer.";
                answerLabel.ForeColor = Color.Tomato;
                return;
            }

            string correctAnswer = gameManager.CurrentQuestion.CorrectAnswer;

            bool isCorrect = gameManager.SubmitAnswer(answer);

            scoreLabel.Text = gameManager.Score.ToString();

            if (isCorrect)
            {
                answerLabel.Text = "Correct! +1 point";
                answerLabel.ForeColor = Color.LimeGreen;
            }
            else
            {
                answerLabel.Text = "Incorrect! The answer was " + correctAnswer;
                answerLabel.ForeColor = Color.Tomato;
            }

            if (gameManager.IsGameOver)
            {
                EndGame(isCorrect ? null : correctAnswer);
            }
            else
            {
                DisplayQuestion();
            }
        }
        private void EndGame(string correctAnswer)
        {
            if (gameManager.Score > currentPlayer.HighScore)
            {
                currentPlayer.UpdateHighScore(gameManager.Score);
                profileManager.SaveProfiles();
            }

            using (GameOverForm gameOverForm = new GameOverForm(
                currentPlayer,
                profileManager,
                gameManager.Score,
                correctAnswer))
            {
                this.Hide();

                DialogResult result = gameOverForm.ShowDialog();

                if (result == DialogResult.Retry)
                {
                    gameManager.StartGame();

                    answerLabel.Text = "";
                    answerTextBox.Enabled = true;
                    submitAnswerButton.Enabled = true;

                    this.Show();
                    DisplayQuestion();
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}
