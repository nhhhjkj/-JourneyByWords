namespace PuteshestviePoSlivam
{
    partial class MainMenuForm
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
            pnlMainMenu = new Panel();
            pnlNameEnpty = new Panel();
            btnBackToMode = new Button();
            btnStartGame = new Button();
            textBoxPlayer2Name = new TextBox();
            lblPlayer2Name = new Label();
            textBoxPlayer1Name = new TextBox();
            lblPlayer1Name = new Label();
            lblNameEntryTitle = new Label();
            btnBack = new Button();
            btnOnePlayer = new Button();
            btnTwoPlayers = new Button();
            label2 = new Label();
            btnExit = new Button();
            btnRecords = new Button();
            btnRules = new Button();
            btnNewGame = new Button();
            lblMenuTitle = new Label();
            pnlMainMenu.SuspendLayout();
            pnlNameEnpty.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainMenu
            // 
            pnlMainMenu.BackColor = Color.FromArgb(235, 217, 184);
            pnlMainMenu.Controls.Add(pnlNameEnpty);
            pnlMainMenu.Controls.Add(btnBack);
            pnlMainMenu.Controls.Add(btnOnePlayer);
            pnlMainMenu.Controls.Add(btnTwoPlayers);
            pnlMainMenu.Controls.Add(label2);
            pnlMainMenu.Controls.Add(btnExit);
            pnlMainMenu.Controls.Add(btnRecords);
            pnlMainMenu.Controls.Add(btnRules);
            pnlMainMenu.Controls.Add(btnNewGame);
            pnlMainMenu.Controls.Add(lblMenuTitle);
            pnlMainMenu.Location = new Point(193, 12);
            pnlMainMenu.Name = "pnlMainMenu";
            pnlMainMenu.Size = new Size(475, 537);
            pnlMainMenu.TabIndex = 0;
            // 
            // pnlNameEnpty
            // 
            pnlNameEnpty.Controls.Add(btnBackToMode);
            pnlNameEnpty.Controls.Add(btnStartGame);
            pnlNameEnpty.Controls.Add(textBoxPlayer2Name);
            pnlNameEnpty.Controls.Add(lblPlayer2Name);
            pnlNameEnpty.Controls.Add(textBoxPlayer1Name);
            pnlNameEnpty.Controls.Add(lblPlayer1Name);
            pnlNameEnpty.Controls.Add(lblNameEntryTitle);
            pnlNameEnpty.Location = new Point(0, 0);
            pnlNameEnpty.Name = "pnlNameEnpty";
            pnlNameEnpty.Size = new Size(475, 483);
            pnlNameEnpty.TabIndex = 9;
            pnlNameEnpty.Visible = false;
            // 
            // btnBackToMode
            // 
            btnBackToMode.BackColor = Color.FromArgb(113, 59, 53);
            btnBackToMode.Cursor = Cursors.Hand;
            btnBackToMode.FlatAppearance.BorderSize = 0;
            btnBackToMode.FlatStyle = FlatStyle.Flat;
            btnBackToMode.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBackToMode.ForeColor = Color.FromArgb(240, 233, 214);
            btnBackToMode.Location = new Point(95, 387);
            btnBackToMode.Name = "btnBackToMode";
            btnBackToMode.Size = new Size(300, 45);
            btnBackToMode.TabIndex = 6;
            btnBackToMode.Text = "Назад";
            btnBackToMode.UseVisualStyleBackColor = false;
            btnBackToMode.Click += btnBackToMode_Click;
            // 
            // btnStartGame
            // 
            btnStartGame.BackColor = Color.FromArgb(113, 59, 53);
            btnStartGame.Cursor = Cursors.Hand;
            btnStartGame.FlatAppearance.BorderSize = 0;
            btnStartGame.FlatStyle = FlatStyle.Flat;
            btnStartGame.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnStartGame.ForeColor = Color.FromArgb(240, 233, 214);
            btnStartGame.Location = new Point(95, 309);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(300, 45);
            btnStartGame.TabIndex = 5;
            btnStartGame.Text = "Начать игру";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // textBoxPlayer2Name
            // 
            textBoxPlayer2Name.Font = new Font("Segoe UI", 11F);
            textBoxPlayer2Name.Location = new Point(95, 211);
            textBoxPlayer2Name.MaxLength = 20;
            textBoxPlayer2Name.Name = "textBoxPlayer2Name";
            textBoxPlayer2Name.Size = new Size(300, 27);
            textBoxPlayer2Name.TabIndex = 4;
            // 
            // lblPlayer2Name
            // 
            lblPlayer2Name.AutoSize = true;
            lblPlayer2Name.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPlayer2Name.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer2Name.Location = new Point(95, 188);
            lblPlayer2Name.Name = "lblPlayer2Name";
            lblPlayer2Name.Size = new Size(153, 20);
            lblPlayer2Name.TabIndex = 3;
            lblPlayer2Name.Text = "Имя второго игрока";
            // 
            // textBoxPlayer1Name
            // 
            textBoxPlayer1Name.Font = new Font("Segoe UI", 11F);
            textBoxPlayer1Name.Location = new Point(95, 120);
            textBoxPlayer1Name.MaxLength = 20;
            textBoxPlayer1Name.Name = "textBoxPlayer1Name";
            textBoxPlayer1Name.Size = new Size(300, 27);
            textBoxPlayer1Name.TabIndex = 2;
            // 
            // lblPlayer1Name
            // 
            lblPlayer1Name.AutoSize = true;
            lblPlayer1Name.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPlayer1Name.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer1Name.Location = new Point(95, 97);
            lblPlayer1Name.Name = "lblPlayer1Name";
            lblPlayer1Name.Size = new Size(155, 20);
            lblPlayer1Name.TabIndex = 1;
            lblPlayer1Name.Text = "Имя первого игрока";
            // 
            // lblNameEntryTitle
            // 
            lblNameEntryTitle.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblNameEntryTitle.ForeColor = Color.FromArgb(48, 30, 24);
            lblNameEntryTitle.Location = new Point(136, 21);
            lblNameEntryTitle.Name = "lblNameEntryTitle";
            lblNameEntryTitle.Size = new Size(208, 34);
            lblNameEntryTitle.TabIndex = 0;
            lblNameEntryTitle.Text = "Представьтесь";
            lblNameEntryTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(107, 121, 80);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBack.ForeColor = Color.FromArgb(240, 232, 216);
            btnBack.Location = new Point(85, 280);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(300, 55);
            btnBack.TabIndex = 8;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Visible = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnOnePlayer
            // 
            btnOnePlayer.BackColor = Color.FromArgb(107, 121, 80);
            btnOnePlayer.Cursor = Cursors.Hand;
            btnOnePlayer.FlatAppearance.BorderSize = 0;
            btnOnePlayer.FlatStyle = FlatStyle.Flat;
            btnOnePlayer.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnOnePlayer.ForeColor = Color.FromArgb(240, 232, 216);
            btnOnePlayer.Location = new Point(85, 120);
            btnOnePlayer.Name = "btnOnePlayer";
            btnOnePlayer.Size = new Size(300, 55);
            btnOnePlayer.TabIndex = 6;
            btnOnePlayer.Text = "Один игрок";
            btnOnePlayer.UseVisualStyleBackColor = false;
            btnOnePlayer.Visible = false;
            btnOnePlayer.Click += btnOnePlayer_Click;
            // 
            // btnTwoPlayers
            // 
            btnTwoPlayers.BackColor = Color.FromArgb(107, 121, 80);
            btnTwoPlayers.Cursor = Cursors.Hand;
            btnTwoPlayers.FlatAppearance.BorderSize = 0;
            btnTwoPlayers.FlatStyle = FlatStyle.Flat;
            btnTwoPlayers.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnTwoPlayers.ForeColor = Color.FromArgb(240, 232, 216);
            btnTwoPlayers.Location = new Point(85, 200);
            btnTwoPlayers.Name = "btnTwoPlayers";
            btnTwoPlayers.Size = new Size(300, 55);
            btnTwoPlayers.TabIndex = 7;
            btnTwoPlayers.Text = "Два игрока";
            btnTwoPlayers.UseVisualStyleBackColor = false;
            btnTwoPlayers.Visible = false;
            btnTwoPlayers.Click += btnTwoPlayers_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 11F, FontStyle.Italic);
            label2.ForeColor = Color.FromArgb(140, 104, 61);
            label2.Location = new Point(71, 495);
            label2.Name = "label2";
            label2.Size = new Size(339, 18);
            label2.TabIndex = 5;
            label2.Text = "\"За каждым словом скрываеться целый мир.\"";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(113, 59, 53);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnExit.ForeColor = Color.FromArgb(240, 232, 216);
            btnExit.Location = new Point(85, 360);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(300, 55);
            btnExit.TabIndex = 4;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.FromArgb(113, 59, 53);
            btnRecords.Cursor = Cursors.Hand;
            btnRecords.FlatAppearance.BorderSize = 0;
            btnRecords.FlatStyle = FlatStyle.Flat;
            btnRecords.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRecords.ForeColor = Color.FromArgb(240, 232, 216);
            btnRecords.Location = new Point(85, 280);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(300, 55);
            btnRecords.TabIndex = 3;
            btnRecords.Text = "Рекорды";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // btnRules
            // 
            btnRules.BackColor = Color.FromArgb(113, 59, 53);
            btnRules.Cursor = Cursors.Hand;
            btnRules.FlatAppearance.BorderSize = 0;
            btnRules.FlatStyle = FlatStyle.Flat;
            btnRules.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRules.ForeColor = Color.FromArgb(240, 232, 216);
            btnRules.Location = new Point(85, 200);
            btnRules.Name = "btnRules";
            btnRules.Size = new Size(300, 55);
            btnRules.TabIndex = 2;
            btnRules.Text = "Правила";
            btnRules.UseVisualStyleBackColor = false;
            btnRules.Click += btnRules_Click;
            // 
            // btnNewGame
            // 
            btnNewGame.BackColor = Color.FromArgb(113, 59, 53);
            btnNewGame.Cursor = Cursors.Hand;
            btnNewGame.FlatAppearance.BorderSize = 0;
            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.Font = new Font("Georgia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNewGame.ForeColor = Color.FromArgb(240, 232, 216);
            btnNewGame.Location = new Point(85, 120);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(300, 55);
            btnNewGame.TabIndex = 1;
            btnNewGame.Text = "Новая игра";
            btnNewGame.UseVisualStyleBackColor = false;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Georgia", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMenuTitle.ForeColor = Color.FromArgb(48, 30, 24);
            lblMenuTitle.Location = new Point(71, 51);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(381, 27);
            lblMenuTitle.TabIndex = 0;
            lblMenuTitle.Text = "ПУТЕШЕСТВИЕ ПО СЛОВАМ";
            lblMenuTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblMenuTitle.Click += lblMenuTitle_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 70, 56);
            ClientSize = new Size(884, 561);
            Controls.Add(pnlMainMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(900, 600);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Путешествие о словам";
            Load += MainMenuForm_Load;
            pnlMainMenu.ResumeLayout(false);
            pnlMainMenu.PerformLayout();
            pnlNameEnpty.ResumeLayout(false);
            pnlNameEnpty.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainMenu;
        private Label lblMenuTitle;
        private Button btnRules;
        private Button btnNewGame;
        private Button btnExit;
        private Button btnRecords;
        private Label label2;
        private Button btnOnePlayer;
        private Button btnBack;
        private Button btnTwoPlayers;
        private Panel pnlNameEnpty;
        private Label lblPlayer1Name;
        private Label lblNameEntryTitle;
        private TextBox textBoxPlayer2Name;
        private Label lblPlayer2Name;
        private TextBox textBoxPlayer1Name;
        private Button btnBackToMode;
        private Button btnStartGame;
    }
}