namespace PuteshestviePoSlivam
{
    partial class FormGame
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGame));
            menuStripMain = new MenuStrip();
            gameToolStripMenuItem = new ToolStripMenuItem();
            finishGameToolStripMenuItem = new ToolStripMenuItem();
            returnMainMenuToolStripMenuItem = new ToolStripMenuItem();
            rulesToolStripMenuItem = new ToolStripMenuItem();
            recordsToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewBoard = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            panelGameInfo = new Panel();
            pnlDice = new Panel();
            btnRollDice = new Button();
            lblDice = new Label();
            pnlPlayer2 = new Panel();
            lblPlayer2Position = new Label();
            lblPayer2Score = new Label();
            lblPlayer2Name = new Label();
            pnlPlayer1 = new Panel();
            lblPlayer1Position = new Label();
            lblPayer1Score = new Label();
            lblPlayer1Name = new Label();
            labelPlayesTitle = new Label();
            lblCurrentTurn = new Label();
            pnlQuestion = new Panel();
            lblTimer = new Label();
            lblAnswer4 = new Label();
            lblAnswer3 = new Label();
            lblAnswer2 = new Label();
            lblAnswer1 = new Label();
            lblQuestion = new Label();
            timerQuestion = new System.Windows.Forms.Timer(components);
            menuStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBoard).BeginInit();
            panelGameInfo.SuspendLayout();
            pnlDice.SuspendLayout();
            pnlPlayer2.SuspendLayout();
            pnlPlayer1.SuspendLayout();
            pnlQuestion.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.BackColor = Color.FromArgb(235, 217, 184);
            menuStripMain.Font = new Font("Segoe UI", 10F);
            menuStripMain.Items.AddRange(new ToolStripItem[] { gameToolStripMenuItem, rulesToolStripMenuItem, recordsToolStripMenuItem, exitToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.RenderMode = ToolStripRenderMode.Professional;
            menuStripMain.Size = new Size(1264, 29);
            menuStripMain.TabIndex = 0;
            menuStripMain.Text = "menuStrip1";
            menuStripMain.ItemClicked += menuStripMain_ItemClicked;
            // 
            // gameToolStripMenuItem
            // 
            gameToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { finishGameToolStripMenuItem, returnMainMenuToolStripMenuItem });
            gameToolStripMenuItem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            gameToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            gameToolStripMenuItem.Name = "gameToolStripMenuItem";
            gameToolStripMenuItem.Size = new Size(59, 25);
            gameToolStripMenuItem.Text = "Игра";
            // 
            // finishGameToolStripMenuItem
            // 
            finishGameToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            finishGameToolStripMenuItem.Name = "finishGameToolStripMenuItem";
            finishGameToolStripMenuItem.Size = new Size(205, 26);
            finishGameToolStripMenuItem.Text = "Завершить игру";
            // 
            // returnMainMenuToolStripMenuItem
            // 
            returnMainMenuToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            returnMainMenuToolStripMenuItem.Name = "returnMainMenuToolStripMenuItem";
            returnMainMenuToolStripMenuItem.Size = new Size(205, 26);
            returnMainMenuToolStripMenuItem.Text = "Главное меню";
            // 
            // rulesToolStripMenuItem
            // 
            rulesToolStripMenuItem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            rulesToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            rulesToolStripMenuItem.Name = "rulesToolStripMenuItem";
            rulesToolStripMenuItem.Size = new Size(87, 25);
            rulesToolStripMenuItem.Text = "Правила";
            // 
            // recordsToolStripMenuItem
            // 
            recordsToolStripMenuItem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            recordsToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            recordsToolStripMenuItem.Name = "recordsToolStripMenuItem";
            recordsToolStripMenuItem.Size = new Size(87, 25);
            recordsToolStripMenuItem.Text = "Рекорды";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            exitToolStripMenuItem.ForeColor = Color.FromArgb(73, 53, 45);
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(70, 25);
            exitToolStripMenuItem.Text = "Выход";
            // 
            // dataGridViewBoard
            // 
            dataGridViewBoard.AllowUserToAddRows = false;
            dataGridViewBoard.AllowUserToDeleteRows = false;
            dataGridViewBoard.AllowUserToResizeColumns = false;
            dataGridViewBoard.AllowUserToResizeRows = false;
            dataGridViewBoard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBoard.BackgroundColor = Color.FromArgb(235, 217, 184);
            dataGridViewBoard.BorderStyle = BorderStyle.None;
            dataGridViewBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBoard.ColumnHeadersVisible = false;
            dataGridViewBoard.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 217, 184);
            dataGridViewCellStyle1.Font = new Font("Georgia", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(113, 59, 53);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(210, 172, 104);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(240, 232, 216);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewBoard.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewBoard.GridColor = Color.FromArgb(196, 154, 82);
            dataGridViewBoard.Location = new Point(30, 100);
            dataGridViewBoard.MultiSelect = false;
            dataGridViewBoard.Name = "dataGridViewBoard";
            dataGridViewBoard.ReadOnly = true;
            dataGridViewBoard.RowHeadersVisible = false;
            dataGridViewBoard.RowTemplate.Height = 85;
            dataGridViewBoard.ScrollBars = ScrollBars.None;
            dataGridViewBoard.Size = new Size(840, 450);
            dataGridViewBoard.TabIndex = 1;
            dataGridViewBoard.CellContentClick += dataGridViewBoard_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Column4";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Column5";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Column6";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // panelGameInfo
            // 
            panelGameInfo.BackColor = Color.FromArgb(235, 217, 184);
            panelGameInfo.BorderStyle = BorderStyle.FixedSingle;
            panelGameInfo.Controls.Add(pnlDice);
            panelGameInfo.Controls.Add(pnlPlayer2);
            panelGameInfo.Controls.Add(pnlPlayer1);
            panelGameInfo.Controls.Add(labelPlayesTitle);
            panelGameInfo.ForeColor = SystemColors.ButtonHighlight;
            panelGameInfo.Location = new Point(900, 100);
            panelGameInfo.Name = "panelGameInfo";
            panelGameInfo.Size = new Size(327, 450);
            panelGameInfo.TabIndex = 2;
            // 
            // pnlDice
            // 
            pnlDice.BackColor = Color.FromArgb(235, 217, 184);
            pnlDice.BorderStyle = BorderStyle.FixedSingle;
            pnlDice.Controls.Add(btnRollDice);
            pnlDice.Controls.Add(lblDice);
            pnlDice.Location = new Point(15, 335);
            pnlDice.Name = "pnlDice";
            pnlDice.Size = new Size(290, 100);
            pnlDice.TabIndex = 5;
            // 
            // btnRollDice
            // 
            btnRollDice.BackColor = Color.FromArgb(113, 59, 53);
            btnRollDice.Cursor = Cursors.Hand;
            btnRollDice.FlatStyle = FlatStyle.Flat;
            btnRollDice.Font = new Font("Georgia", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRollDice.ForeColor = Color.FromArgb(240, 233, 214);
            btnRollDice.Location = new Point(20, 55);
            btnRollDice.Name = "btnRollDice";
            btnRollDice.Size = new Size(250, 35);
            btnRollDice.TabIndex = 1;
            btnRollDice.Text = "Бросить кубик";
            btnRollDice.UseVisualStyleBackColor = false;
            btnRollDice.Click += btnRollDice_Click;
            // 
            // lblDice
            // 
            lblDice.AutoSize = true;
            lblDice.BackColor = Color.FromArgb(235, 217, 184);
            lblDice.Font = new Font("Georgia", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblDice.ForeColor = Color.FromArgb(73, 53, 45);
            lblDice.Location = new Point(10, 10);
            lblDice.Name = "lblDice";
            lblDice.Size = new Size(97, 25);
            lblDice.TabIndex = 0;
            lblDice.Text = "Кубик -";
            lblDice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPlayer2
            // 
            pnlPlayer2.BackColor = Color.FromArgb(240, 232, 216);
            pnlPlayer2.BackgroundImage = (Image)resources.GetObject("pnlPlayer2.BackgroundImage");
            pnlPlayer2.BackgroundImageLayout = ImageLayout.Stretch;
            pnlPlayer2.BorderStyle = BorderStyle.FixedSingle;
            pnlPlayer2.Controls.Add(lblPlayer2Position);
            pnlPlayer2.Controls.Add(lblPayer2Score);
            pnlPlayer2.Controls.Add(lblPlayer2Name);
            pnlPlayer2.Location = new Point(15, 220);
            pnlPlayer2.Name = "pnlPlayer2";
            pnlPlayer2.Size = new Size(290, 100);
            pnlPlayer2.TabIndex = 4;
            // 
            // lblPlayer2Position
            // 
            lblPlayer2Position.AutoSize = true;
            lblPlayer2Position.BackColor = Color.Transparent;
            lblPlayer2Position.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPlayer2Position.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer2Position.Location = new Point(144, 54);
            lblPlayer2Position.Name = "lblPlayer2Position";
            lblPlayer2Position.Size = new Size(79, 20);
            lblPlayer2Position.TabIndex = 2;
            lblPlayer2Position.Text = "Клетка: 1";
            // 
            // lblPayer2Score
            // 
            lblPayer2Score.AutoSize = true;
            lblPayer2Score.BackColor = Color.Transparent;
            lblPayer2Score.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPayer2Score.ForeColor = Color.FromArgb(48, 30, 24);
            lblPayer2Score.Location = new Point(48, 54);
            lblPayer2Score.Name = "lblPayer2Score";
            lblPayer2Score.Size = new Size(62, 20);
            lblPayer2Score.TabIndex = 1;
            lblPayer2Score.Text = "Очки: 0";
            // 
            // lblPlayer2Name
            // 
            lblPlayer2Name.AutoSize = true;
            lblPlayer2Name.BackColor = Color.Transparent;
            lblPlayer2Name.Font = new Font("Georgia", 12.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPlayer2Name.ForeColor = Color.FromArgb(73, 53, 45);
            lblPlayer2Name.Location = new Point(87, 18);
            lblPlayer2Name.Name = "lblPlayer2Name";
            lblPlayer2Name.Size = new Size(82, 20);
            lblPlayer2Name.TabIndex = 0;
            lblPlayer2Name.Text = "Игрок 2";
            // 
            // pnlPlayer1
            // 
            pnlPlayer1.BackColor = Color.FromArgb(240, 232, 216);
            pnlPlayer1.BackgroundImage = (Image)resources.GetObject("pnlPlayer1.BackgroundImage");
            pnlPlayer1.BackgroundImageLayout = ImageLayout.Stretch;
            pnlPlayer1.BorderStyle = BorderStyle.FixedSingle;
            pnlPlayer1.Controls.Add(lblPlayer1Position);
            pnlPlayer1.Controls.Add(lblPayer1Score);
            pnlPlayer1.Controls.Add(lblPlayer1Name);
            pnlPlayer1.Location = new Point(15, 100);
            pnlPlayer1.Name = "pnlPlayer1";
            pnlPlayer1.Size = new Size(290, 100);
            pnlPlayer1.TabIndex = 3;
            // 
            // lblPlayer1Position
            // 
            lblPlayer1Position.AutoSize = true;
            lblPlayer1Position.BackColor = Color.Transparent;
            lblPlayer1Position.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPlayer1Position.ForeColor = Color.FromArgb(48, 30, 24);
            lblPlayer1Position.Location = new Point(144, 53);
            lblPlayer1Position.Name = "lblPlayer1Position";
            lblPlayer1Position.Size = new Size(79, 20);
            lblPlayer1Position.TabIndex = 2;
            lblPlayer1Position.Text = "Клетка: 1";
            // 
            // lblPayer1Score
            // 
            lblPayer1Score.AutoSize = true;
            lblPayer1Score.BackColor = Color.Transparent;
            lblPayer1Score.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPayer1Score.ForeColor = Color.FromArgb(48, 30, 24);
            lblPayer1Score.Location = new Point(48, 53);
            lblPayer1Score.Name = "lblPayer1Score";
            lblPayer1Score.Size = new Size(62, 20);
            lblPayer1Score.TabIndex = 1;
            lblPayer1Score.Text = "Очки: 0";
            // 
            // lblPlayer1Name
            // 
            lblPlayer1Name.AutoSize = true;
            lblPlayer1Name.BackColor = Color.Transparent;
            lblPlayer1Name.Font = new Font("Georgia", 12.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblPlayer1Name.ForeColor = Color.FromArgb(73, 53, 45);
            lblPlayer1Name.Location = new Point(87, 18);
            lblPlayer1Name.Name = "lblPlayer1Name";
            lblPlayer1Name.Size = new Size(79, 20);
            lblPlayer1Name.TabIndex = 0;
            lblPlayer1Name.Text = "Игрок 1";
            // 
            // labelPlayesTitle
            // 
            labelPlayesTitle.AutoSize = true;
            labelPlayesTitle.Font = new Font("Georgia", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelPlayesTitle.ForeColor = Color.FromArgb(73, 53, 45);
            labelPlayesTitle.Location = new Point(90, 51);
            labelPlayesTitle.Name = "labelPlayesTitle";
            labelPlayesTitle.Size = new Size(113, 25);
            labelPlayesTitle.TabIndex = 0;
            labelPlayesTitle.Text = "ИГРОКИ";
            // 
            // lblCurrentTurn
            // 
            lblCurrentTurn.AutoSize = true;
            lblCurrentTurn.BackColor = Color.FromArgb(235, 217, 184);
            lblCurrentTurn.Font = new Font("Georgia", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblCurrentTurn.ForeColor = Color.FromArgb(73, 53, 45);
            lblCurrentTurn.Location = new Point(30, 62);
            lblCurrentTurn.Name = "lblCurrentTurn";
            lblCurrentTurn.Size = new Size(139, 23);
            lblCurrentTurn.TabIndex = 3;
            lblCurrentTurn.Text = "Ход игрока 1";
            lblCurrentTurn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlQuestion
            // 
            pnlQuestion.BackColor = Color.FromArgb(235, 217, 184);
            pnlQuestion.BorderStyle = BorderStyle.FixedSingle;
            pnlQuestion.Controls.Add(lblTimer);
            pnlQuestion.Controls.Add(lblAnswer4);
            pnlQuestion.Controls.Add(lblAnswer3);
            pnlQuestion.Controls.Add(lblAnswer2);
            pnlQuestion.Controls.Add(lblAnswer1);
            pnlQuestion.Controls.Add(lblQuestion);
            pnlQuestion.Location = new Point(30, 570);
            pnlQuestion.Name = "pnlQuestion";
            pnlQuestion.Size = new Size(840, 150);
            pnlQuestion.TabIndex = 4;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Georgia", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblTimer.ForeColor = Color.FromArgb(73, 53, 45);
            lblTimer.Location = new Point(607, 14);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(133, 18);
            lblTimer.TabIndex = 5;
            lblTimer.Text = "Время: 30 сек.";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAnswer4
            // 
            lblAnswer4.AutoSize = true;
            lblAnswer4.BackColor = Color.FromArgb(113, 59, 53);
            lblAnswer4.Cursor = Cursors.Hand;
            lblAnswer4.FlatStyle = FlatStyle.Flat;
            lblAnswer4.Font = new Font("Georgia", 12F);
            lblAnswer4.ForeColor = Color.FromArgb(240, 233, 214);
            lblAnswer4.Location = new Point(425, 105);
            lblAnswer4.Name = "lblAnswer4";
            lblAnswer4.Size = new Size(82, 18);
            lblAnswer4.TabIndex = 4;
            lblAnswer4.Text = "Вариант 4";
            // 
            // lblAnswer3
            // 
            lblAnswer3.AutoSize = true;
            lblAnswer3.BackColor = Color.FromArgb(113, 59, 53);
            lblAnswer3.Cursor = Cursors.Hand;
            lblAnswer3.FlatStyle = FlatStyle.Flat;
            lblAnswer3.Font = new Font("Georgia", 12F);
            lblAnswer3.ForeColor = Color.FromArgb(240, 233, 214);
            lblAnswer3.Location = new Point(15, 105);
            lblAnswer3.Name = "lblAnswer3";
            lblAnswer3.Size = new Size(82, 18);
            lblAnswer3.TabIndex = 3;
            lblAnswer3.Text = "Вариант 3";
            // 
            // lblAnswer2
            // 
            lblAnswer2.AutoSize = true;
            lblAnswer2.BackColor = Color.FromArgb(113, 59, 53);
            lblAnswer2.Cursor = Cursors.Hand;
            lblAnswer2.FlatStyle = FlatStyle.Flat;
            lblAnswer2.Font = new Font("Georgia", 12F);
            lblAnswer2.ForeColor = Color.FromArgb(240, 233, 214);
            lblAnswer2.Location = new Point(425, 60);
            lblAnswer2.Name = "lblAnswer2";
            lblAnswer2.Size = new Size(82, 18);
            lblAnswer2.TabIndex = 2;
            lblAnswer2.Text = "Вариант 2";
            // 
            // lblAnswer1
            // 
            lblAnswer1.AutoSize = true;
            lblAnswer1.BackColor = Color.FromArgb(113, 59, 53);
            lblAnswer1.Cursor = Cursors.Hand;
            lblAnswer1.FlatStyle = FlatStyle.Flat;
            lblAnswer1.Font = new Font("Georgia", 12F);
            lblAnswer1.ForeColor = Color.FromArgb(240, 233, 214);
            lblAnswer1.Location = new Point(15, 60);
            lblAnswer1.Name = "lblAnswer1";
            lblAnswer1.Size = new Size(81, 18);
            lblAnswer1.TabIndex = 1;
            lblAnswer1.Text = "Вариант 1";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Georgia", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblQuestion.ForeColor = Color.FromArgb(73, 53, 45);
            lblQuestion.Location = new Point(15, 10);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(356, 23);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "Выберите правельный вариант:";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerQuestion
            // 
            timerQuestion.Interval = 1000;
            timerQuestion.Tick += timerQuestion_Tick;
            // 
            // FormGame
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(38, 59, 58);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1264, 728);
            Controls.Add(pnlQuestion);
            Controls.Add(lblCurrentTurn);
            Controls.Add(panelGameInfo);
            Controls.Add(dataGridViewBoard);
            Controls.Add(menuStripMain);
            MinimumSize = new Size(1200, 700);
            Name = "FormGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Путешетвие по словам";
            WindowState = FormWindowState.Maximized;
            Load += FormGame_Load;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBoard).EndInit();
            panelGameInfo.ResumeLayout(false);
            panelGameInfo.PerformLayout();
            pnlDice.ResumeLayout(false);
            pnlDice.PerformLayout();
            pnlPlayer2.ResumeLayout(false);
            pnlPlayer2.PerformLayout();
            pnlPlayer1.ResumeLayout(false);
            pnlPlayer1.PerformLayout();
            pnlQuestion.ResumeLayout(false);
            pnlQuestion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem gameToolStripMenuItem;
        private ToolStripMenuItem rulesToolStripMenuItem;
        private ToolStripMenuItem recordsToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem finishGameToolStripMenuItem;
        private ToolStripMenuItem returnMainMenuToolStripMenuItem;
        private DataGridView dataGridViewBoard;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Panel panelGameInfo;
        private Label labelPlayesTitle;
        private Panel pnlPlayer1;
        private Label lblPlayer1Position;
        private Label lblPayer1Score;
        private Label lblPlayer1Name;
        private Panel pnlPlayer2;
        private Label lblPlayer2Position;
        private Label lblPayer2Score;
        private Label lblPlayer2Name;
        private Panel pnlDice;
        private Label lblDice;
        private Button btnRollDice;
        private Label lblCurrentTurn;
        private Panel pnlQuestion;
        private Label lblAnswer1;
        private Label lblQuestion;
        private Label lblAnswer4;
        private Label lblAnswer3;
        private Label lblAnswer2;
        private Label lblTimer;
        private System.Windows.Forms.Timer timerQuestion;
    }
}
