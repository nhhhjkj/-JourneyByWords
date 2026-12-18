namespace PuteshestviePoSlivam
{
    partial class ResultsForm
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
            lblResultsTitle = new Label();
            pnlWinner = new Panel();
            lblWinnerName = new Label();
            lblWinnerTitle = new Label();
            pnlResults = new Panel();
            lblPlayer2Result = new Label();
            lblPlayer1Result = new Label();
            lblScoreTitle = new Label();
            lblGameResult = new Label();
            btnPlayAgain = new Button();
            btnMainMenu = new Button();
            pnlWinner.SuspendLayout();
            pnlResults.SuspendLayout();
            SuspendLayout();
            // 
            // lblResultsTitle
            // 
            lblResultsTitle.AutoSize = true;
            lblResultsTitle.Font = new Font("Georgia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblResultsTitle.ForeColor = Color.FromArgb(240, 233, 214);
            lblResultsTitle.Location = new Point(98, 24);
            lblResultsTitle.Name = "lblResultsTitle";
            lblResultsTitle.Size = new Size(398, 34);
            lblResultsTitle.TabIndex = 0;
            lblResultsTitle.Text = "ИТОГИ ПУТЕШЕСТВИЯ";
            lblResultsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlWinner
            // 
            pnlWinner.BackColor = Color.FromArgb(235, 217, 184);
            pnlWinner.BorderStyle = BorderStyle.FixedSingle;
            pnlWinner.Controls.Add(lblWinnerName);
            pnlWinner.Controls.Add(lblWinnerTitle);
            pnlWinner.Location = new Point(50, 110);
            pnlWinner.Name = "pnlWinner";
            pnlWinner.Size = new Size(500, 140);
            pnlWinner.TabIndex = 1;
            // 
            // lblWinnerName
            // 
            lblWinnerName.AutoSize = true;
            lblWinnerName.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWinnerName.ForeColor = Color.FromArgb(48, 30, 24);
            lblWinnerName.Location = new Point(175, 58);
            lblWinnerName.Name = "lblWinnerName";
            lblWinnerName.Size = new Size(111, 29);
            lblWinnerName.TabIndex = 1;
            lblWinnerName.Text = "Игрок 1";
            lblWinnerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWinnerTitle
            // 
            lblWinnerTitle.AutoSize = true;
            lblWinnerTitle.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWinnerTitle.ForeColor = Color.FromArgb(113, 59, 53);
            lblWinnerTitle.Location = new Point(154, 12);
            lblWinnerTitle.Name = "lblWinnerTitle";
            lblWinnerTitle.Size = new Size(161, 23);
            lblWinnerTitle.TabIndex = 0;
            lblWinnerTitle.Text = "ПОБЕДИТЕЛЬ";
            lblWinnerTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlResults
            // 
            pnlResults.BackColor = Color.FromArgb(235, 217, 184);
            pnlResults.BorderStyle = BorderStyle.FixedSingle;
            pnlResults.Controls.Add(lblPlayer2Result);
            pnlResults.Controls.Add(lblPlayer1Result);
            pnlResults.Controls.Add(lblScoreTitle);
            pnlResults.Location = new Point(50, 275);
            pnlResults.Name = "pnlResults";
            pnlResults.Size = new Size(500, 210);
            pnlResults.TabIndex = 2;
            pnlResults.Paint += pnlResults_Paint;
            // 
            // lblPlayer2Result
            // 
            lblPlayer2Result.AutoSize = true;
            lblPlayer2Result.Font = new Font("Georgia", 13F);
            lblPlayer2Result.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer2Result.Location = new Point(25, 135);
            lblPlayer2Result.Name = "lblPlayer2Result";
            lblPlayer2Result.Size = new Size(156, 21);
            lblPlayer2Result.TabIndex = 2;
            lblPlayer2Result.Text = "Игрок 2 - 0 очков";
            lblPlayer2Result.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPlayer1Result
            // 
            lblPlayer1Result.AutoSize = true;
            lblPlayer1Result.Font = new Font("Georgia", 13F);
            lblPlayer1Result.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer1Result.Location = new Point(25, 75);
            lblPlayer1Result.Name = "lblPlayer1Result";
            lblPlayer1Result.Size = new Size(154, 21);
            lblPlayer1Result.TabIndex = 1;
            lblPlayer1Result.Text = "Игрок 1 - 0 очков";
            lblPlayer1Result.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblScoreTitle
            // 
            lblScoreTitle.AutoSize = true;
            lblScoreTitle.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblScoreTitle.ForeColor = Color.FromArgb(48, 30, 24);
            lblScoreTitle.Location = new Point(15, 15);
            lblScoreTitle.Name = "lblScoreTitle";
            lblScoreTitle.Size = new Size(221, 23);
            lblScoreTitle.TabIndex = 0;
            lblScoreTitle.Text = "НАБРАННЫЕ ОЧКИ";
            lblScoreTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGameResult
            // 
            lblGameResult.AutoSize = true;
            lblGameResult.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGameResult.ForeColor = Color.FromArgb(240, 233, 214);
            lblGameResult.Location = new Point(205, 517);
            lblGameResult.Name = "lblGameResult";
            lblGameResult.Size = new Size(184, 23);
            lblGameResult.TabIndex = 3;
            lblGameResult.Text = "Игра завершена!";
            lblGameResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPlayAgain
            // 
            btnPlayAgain.BackColor = Color.FromArgb(113, 59, 53);
            btnPlayAgain.Cursor = Cursors.Hand;
            btnPlayAgain.FlatAppearance.BorderSize = 0;
            btnPlayAgain.FlatStyle = FlatStyle.Flat;
            btnPlayAgain.Font = new Font("Georgia", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnPlayAgain.ForeColor = Color.FromArgb(240, 233, 214);
            btnPlayAgain.Location = new Point(50, 573);
            btnPlayAgain.Name = "btnPlayAgain";
            btnPlayAgain.Size = new Size(230, 45);
            btnPlayAgain.TabIndex = 4;
            btnPlayAgain.Text = "Новая игра";
            btnPlayAgain.UseVisualStyleBackColor = false;
            btnPlayAgain.Click += btnPlayAgain_Click;
            // 
            // btnMainMenu
            // 
            btnMainMenu.BackColor = Color.FromArgb(113, 59, 53);
            btnMainMenu.Cursor = Cursors.Hand;
            btnMainMenu.FlatAppearance.BorderSize = 0;
            btnMainMenu.FlatStyle = FlatStyle.Flat;
            btnMainMenu.Font = new Font("Georgia", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnMainMenu.ForeColor = Color.FromArgb(240, 233, 214);
            btnMainMenu.Location = new Point(320, 573);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(230, 45);
            btnMainMenu.TabIndex = 5;
            btnMainMenu.Text = "В главное меню";
            btnMainMenu.UseVisualStyleBackColor = false;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 70, 56);
            ClientSize = new Size(584, 661);
            Controls.Add(btnMainMenu);
            Controls.Add(btnPlayAgain);
            Controls.Add(lblGameResult);
            Controls.Add(pnlResults);
            Controls.Add(pnlWinner);
            Controls.Add(lblResultsTitle);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ResultsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Результат игры";
            pnlWinner.ResumeLayout(false);
            pnlWinner.PerformLayout();
            pnlResults.ResumeLayout(false);
            pnlResults.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResultsTitle;
        private Panel pnlWinner;
        private Label lblWinnerName;
        private Label lblWinnerTitle;
        private Panel pnlResults;
        private Label lblPlayer1Result;
        private Label lblScoreTitle;
        private Label lblPlayer2Result;
        private Label lblGameResult;
        private Button btnPlayAgain;
        private Button btnMainMenu;
    }
}