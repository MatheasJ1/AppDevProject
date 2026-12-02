namespace TriviaGame.Forms
{
    partial class GameForm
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
            this.playerNameLabel = new System.Windows.Forms.Label();
            this.scoreTitleLabel = new System.Windows.Forms.Label();
            this.scoreLabel = new System.Windows.Forms.Label();
            this.scorePanel = new System.Windows.Forms.Panel();
            this.questionPanel = new System.Windows.Forms.Panel();
            this.questionLabel = new System.Windows.Forms.Label();
            this.questionTitleLabel = new System.Windows.Forms.Label();
            this.answerTitleLabel = new System.Windows.Forms.Label();
            this.answerTextBox = new System.Windows.Forms.TextBox();
            this.submitAnswerButton = new System.Windows.Forms.Button();
            this.answerLabel = new System.Windows.Forms.Label();
            this.quitGameButton = new System.Windows.Forms.Button();
            this.scorePanel.SuspendLayout();
            this.questionPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // playerNameLabel
            // 
            this.playerNameLabel.AutoSize = true;
            this.playerNameLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playerNameLabel.Location = new System.Drawing.Point(20, 20);
            this.playerNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.playerNameLabel.Name = "playerNameLabel";
            this.playerNameLabel.Size = new System.Drawing.Size(85, 32);
            this.playerNameLabel.TabIndex = 0;
            this.playerNameLabel.Text = "Player";
            // 
            // scoreTitleLabel
            // 
            this.scoreTitleLabel.AutoSize = true;
            this.scoreTitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scoreTitleLabel.Location = new System.Drawing.Point(20, 15);
            this.scoreTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.scoreTitleLabel.Name = "scoreTitleLabel";
            this.scoreTitleLabel.Size = new System.Drawing.Size(91, 17);
            this.scoreTitleLabel.TabIndex = 1;
            this.scoreTitleLabel.Text = "Current Score";
            // 
            // scoreLabel
            // 
            this.scoreLabel.AutoSize = true;
            this.scoreLabel.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scoreLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.scoreLabel.Location = new System.Drawing.Point(44, 32);
            this.scoreLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.scoreLabel.Name = "scoreLabel";
            this.scoreLabel.Size = new System.Drawing.Size(40, 47);
            this.scoreLabel.TabIndex = 2;
            this.scoreLabel.Text = "0";
            // 
            // scorePanel
            // 
            this.scorePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.scorePanel.Controls.Add(this.scoreTitleLabel);
            this.scorePanel.Controls.Add(this.scoreLabel);
            this.scorePanel.Location = new System.Drawing.Point(636, 20);
            this.scorePanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.scorePanel.Name = "scorePanel";
            this.scorePanel.Size = new System.Drawing.Size(135, 85);
            this.scorePanel.TabIndex = 3;
            // 
            // questionPanel
            // 
            this.questionPanel.Controls.Add(this.questionLabel);
            this.questionPanel.Controls.Add(this.questionTitleLabel);
            this.questionPanel.Location = new System.Drawing.Point(13, 115);
            this.questionPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.questionPanel.Name = "questionPanel";
            this.questionPanel.Size = new System.Drawing.Size(758, 230);
            this.questionPanel.TabIndex = 4;
            // 
            // questionLabel
            // 
            this.questionLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(39)))), ((int)(((byte)(57)))));
            this.questionLabel.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.questionLabel.Location = new System.Drawing.Point(8, 53);
            this.questionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.questionLabel.Name = "questionLabel";
            this.questionLabel.Size = new System.Drawing.Size(746, 166);
            this.questionLabel.TabIndex = 1;
            this.questionLabel.Text = "What is the capital of Canada?";
            this.questionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // questionTitleLabel
            // 
            this.questionTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.questionTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(139)))), ((int)(((byte)(250)))));
            this.questionTitleLabel.Location = new System.Drawing.Point(7, 12);
            this.questionTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.questionTitleLabel.Name = "questionTitleLabel";
            this.questionTitleLabel.Size = new System.Drawing.Size(718, 41);
            this.questionTitleLabel.TabIndex = 0;
            this.questionTitleLabel.Text = "QUESTION 1";
            // 
            // answerTitleLabel
            // 
            this.answerTitleLabel.AutoSize = true;
            this.answerTitleLabel.Location = new System.Drawing.Point(13, 350);
            this.answerTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.answerTitleLabel.Name = "answerTitleLabel";
            this.answerTitleLabel.Size = new System.Drawing.Size(95, 20);
            this.answerTitleLabel.TabIndex = 5;
            this.answerTitleLabel.Text = "Your answer";
            // 
            // answerTextBox
            // 
            this.answerTextBox.Location = new System.Drawing.Point(13, 375);
            this.answerTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.answerTextBox.Name = "answerTextBox";
            this.answerTextBox.Size = new System.Drawing.Size(758, 27);
            this.answerTextBox.TabIndex = 6;
            // 
            // submitAnswerButton
            // 
            this.submitAnswerButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.submitAnswerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.submitAnswerButton.FlatAppearance.BorderSize = 0;
            this.submitAnswerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.submitAnswerButton.Location = new System.Drawing.Point(13, 427);
            this.submitAnswerButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.submitAnswerButton.Name = "submitAnswerButton";
            this.submitAnswerButton.Size = new System.Drawing.Size(758, 42);
            this.submitAnswerButton.TabIndex = 7;
            this.submitAnswerButton.Text = "Submit Answer";
            this.submitAnswerButton.UseVisualStyleBackColor = false;
            this.submitAnswerButton.Click += new System.EventHandler(this.submitAnswerButton_Click);
            // 
            // answerLabel
            // 
            this.answerLabel.AutoSize = true;
            this.answerLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answerLabel.Location = new System.Drawing.Point(13, 474);
            this.answerLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.answerLabel.Name = "answerLabel";
            this.answerLabel.Size = new System.Drawing.Size(0, 21);
            this.answerLabel.TabIndex = 8;
            // 
            // quitGameButton
            // 
            this.quitGameButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.quitGameButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quitGameButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.quitGameButton.Location = new System.Drawing.Point(13, 512);
            this.quitGameButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.quitGameButton.Name = "quitGameButton";
            this.quitGameButton.Size = new System.Drawing.Size(112, 35);
            this.quitGameButton.TabIndex = 9;
            this.quitGameButton.Text = "Quit Game";
            this.quitGameButton.UseVisualStyleBackColor = true;
            this.quitGameButton.Click += new System.EventHandler(this.quitGameButton_Click);
            // 
            // GameForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.quitGameButton);
            this.Controls.Add(this.answerLabel);
            this.Controls.Add(this.submitAnswerButton);
            this.Controls.Add(this.answerTextBox);
            this.Controls.Add(this.answerTitleLabel);
            this.Controls.Add(this.questionPanel);
            this.Controls.Add(this.scorePanel);
            this.Controls.Add(this.playerNameLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trivia Game - Playing";
            this.scorePanel.ResumeLayout(false);
            this.scorePanel.PerformLayout();
            this.questionPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label playerNameLabel;
        private System.Windows.Forms.Label scoreTitleLabel;
        private System.Windows.Forms.Label scoreLabel;
        private System.Windows.Forms.Panel scorePanel;
        private System.Windows.Forms.Panel questionPanel;
        private System.Windows.Forms.Label questionLabel;
        private System.Windows.Forms.Label questionTitleLabel;
        private System.Windows.Forms.Label answerTitleLabel;
        private System.Windows.Forms.TextBox answerTextBox;
        private System.Windows.Forms.Button submitAnswerButton;
        private System.Windows.Forms.Label answerLabel;
        private System.Windows.Forms.Button quitGameButton;
    }
}