namespace TriviaGame.Forms
{
    partial class GameOverForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.mainMenuButton = new System.Windows.Forms.Button();
            this.scoreboardButton = new System.Windows.Forms.Button();
            this.playAgainButton = new System.Windows.Forms.Button();
            this.correctAnswerPanel = new System.Windows.Forms.Panel();
            this.correctAnswerLabel = new System.Windows.Forms.Label();
            this.correctAnswerTitleLabel = new System.Windows.Forms.Label();
            this.resultPanel = new System.Windows.Forms.Panel();
            this.correctAnswersLabel = new System.Windows.Forms.Label();
            this.finalScoreLabel = new System.Windows.Forms.Label();
            this.finalScoreTitleLabel = new System.Windows.Forms.Label();
            this.playerLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.correctAnswerPanel.SuspendLayout();
            this.resultPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.mainMenuButton);
            this.panel1.Controls.Add(this.scoreboardButton);
            this.panel1.Controls.Add(this.playAgainButton);
            this.panel1.Controls.Add(this.correctAnswerPanel);
            this.panel1.Controls.Add(this.resultPanel);
            this.panel1.Controls.Add(this.playerLabel);
            this.panel1.Controls.Add(this.titleLabel);
            this.panel1.Location = new System.Drawing.Point(171, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(462, 530);
            this.panel1.TabIndex = 7;
            // 
            // mainMenuButton
            // 
            this.mainMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.mainMenuButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mainMenuButton.Location = new System.Drawing.Point(84, 474);
            this.mainMenuButton.Name = "mainMenuButton";
            this.mainMenuButton.Size = new System.Drawing.Size(280, 40);
            this.mainMenuButton.TabIndex = 13;
            this.mainMenuButton.Text = "Main Menu";
            this.mainMenuButton.UseVisualStyleBackColor = true;
            this.mainMenuButton.Click += new System.EventHandler(this.mainMenuButton_Click);
            // 
            // scoreboardButton
            // 
            this.scoreboardButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.scoreboardButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.scoreboardButton.FlatAppearance.BorderSize = 0;
            this.scoreboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scoreboardButton.Location = new System.Drawing.Point(84, 428);
            this.scoreboardButton.Name = "scoreboardButton";
            this.scoreboardButton.Size = new System.Drawing.Size(280, 40);
            this.scoreboardButton.TabIndex = 12;
            this.scoreboardButton.Text = "Scoreboard";
            this.scoreboardButton.UseVisualStyleBackColor = false;
            this.scoreboardButton.Click += new System.EventHandler(this.scoreboardButton_Click);
            // 
            // playAgainButton
            // 
            this.playAgainButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.playAgainButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playAgainButton.FlatAppearance.BorderSize = 0;
            this.playAgainButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playAgainButton.Location = new System.Drawing.Point(84, 382);
            this.playAgainButton.Name = "playAgainButton";
            this.playAgainButton.Size = new System.Drawing.Size(280, 40);
            this.playAgainButton.TabIndex = 11;
            this.playAgainButton.Text = "Play Again";
            this.playAgainButton.UseVisualStyleBackColor = false;
            this.playAgainButton.Click += new System.EventHandler(this.playAgainButton_Click);
            // 
            // correctAnswerPanel
            // 
            this.correctAnswerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(38)))), ((int)(((byte)(57)))));
            this.correctAnswerPanel.Controls.Add(this.correctAnswerLabel);
            this.correctAnswerPanel.Controls.Add(this.correctAnswerTitleLabel);
            this.correctAnswerPanel.Location = new System.Drawing.Point(84, 227);
            this.correctAnswerPanel.Name = "correctAnswerPanel";
            this.correctAnswerPanel.Size = new System.Drawing.Size(280, 106);
            this.correctAnswerPanel.TabIndex = 10;
            // 
            // correctAnswerLabel
            // 
            this.correctAnswerLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.correctAnswerLabel.Location = new System.Drawing.Point(0, 30);
            this.correctAnswerLabel.Name = "correctAnswerLabel";
            this.correctAnswerLabel.Size = new System.Drawing.Size(280, 60);
            this.correctAnswerLabel.TabIndex = 1;
            this.correctAnswerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // correctAnswerTitleLabel
            // 
            this.correctAnswerTitleLabel.ForeColor = System.Drawing.Color.Salmon;
            this.correctAnswerTitleLabel.Location = new System.Drawing.Point(0, 5);
            this.correctAnswerTitleLabel.Name = "correctAnswerTitleLabel";
            this.correctAnswerTitleLabel.Size = new System.Drawing.Size(280, 25);
            this.correctAnswerTitleLabel.TabIndex = 0;
            this.correctAnswerTitleLabel.Text = "Correct Answer";
            this.correctAnswerTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // resultPanel
            // 
            this.resultPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.resultPanel.Controls.Add(this.correctAnswersLabel);
            this.resultPanel.Controls.Add(this.finalScoreLabel);
            this.resultPanel.Controls.Add(this.finalScoreTitleLabel);
            this.resultPanel.Location = new System.Drawing.Point(84, 105);
            this.resultPanel.Name = "resultPanel";
            this.resultPanel.Size = new System.Drawing.Size(280, 116);
            this.resultPanel.TabIndex = 9;
            // 
            // correctAnswersLabel
            // 
            this.correctAnswersLabel.ForeColor = System.Drawing.Color.Silver;
            this.correctAnswersLabel.Location = new System.Drawing.Point(0, 90);
            this.correctAnswersLabel.Name = "correctAnswersLabel";
            this.correctAnswersLabel.Size = new System.Drawing.Size(280, 20);
            this.correctAnswersLabel.TabIndex = 2;
            this.correctAnswersLabel.Text = "Correct answers";
            this.correctAnswersLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // finalScoreLabel
            // 
            this.finalScoreLabel.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.finalScoreLabel.ForeColor = System.Drawing.Color.Gold;
            this.finalScoreLabel.Location = new System.Drawing.Point(0, 30);
            this.finalScoreLabel.Name = "finalScoreLabel";
            this.finalScoreLabel.Size = new System.Drawing.Size(280, 60);
            this.finalScoreLabel.TabIndex = 1;
            this.finalScoreLabel.Text = "0";
            this.finalScoreLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // finalScoreTitleLabel
            // 
            this.finalScoreTitleLabel.ForeColor = System.Drawing.Color.Silver;
            this.finalScoreTitleLabel.Location = new System.Drawing.Point(0, 5);
            this.finalScoreTitleLabel.Name = "finalScoreTitleLabel";
            this.finalScoreTitleLabel.Size = new System.Drawing.Size(280, 25);
            this.finalScoreTitleLabel.TabIndex = 0;
            this.finalScoreTitleLabel.Text = "FINAL SCORE";
            this.finalScoreTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // playerLabel
            // 
            this.playerLabel.AutoSize = true;
            this.playerLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playerLabel.ForeColor = System.Drawing.Color.Silver;
            this.playerLabel.Location = new System.Drawing.Point(83, 72);
            this.playerLabel.Name = "playerLabel";
            this.playerLabel.Size = new System.Drawing.Size(189, 25);
            this.playerLabel.TabIndex = 8;
            this.playerLabel.Text = "Great Effort, Player!";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(78, 22);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(236, 50);
            this.titleLabel.TabIndex = 7;
            this.titleLabel.Text = "GAME OVER";
            // 
            // GameOverForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GameOverForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trivia Game - Results";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.correctAnswerPanel.ResumeLayout(false);
            this.resultPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button mainMenuButton;
        private System.Windows.Forms.Button scoreboardButton;
        private System.Windows.Forms.Button playAgainButton;
        private System.Windows.Forms.Panel correctAnswerPanel;
        private System.Windows.Forms.Label correctAnswerLabel;
        private System.Windows.Forms.Label correctAnswerTitleLabel;
        private System.Windows.Forms.Panel resultPanel;
        private System.Windows.Forms.Label correctAnswersLabel;
        private System.Windows.Forms.Label finalScoreLabel;
        private System.Windows.Forms.Label finalScoreTitleLabel;
        private System.Windows.Forms.Label playerLabel;
        private System.Windows.Forms.Label titleLabel;
    }
}