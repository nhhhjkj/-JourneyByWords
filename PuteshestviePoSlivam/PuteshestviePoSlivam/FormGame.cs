namespace PuteshestviePoSlivam
{
    public partial class FormGame : Form
    {
        private int remainingTime = 30;

        private Random random = new Random();

        private int playersCount = 1;

        private string player1Name = "Игрок 1";
        private string player2Name = "Игрок 2";

        private int player1Position = 1;
        private int player2Position = 1;

        private int player1Score = 0;
        private int player2Score = 0;

        // Номер игрока, чей сейчас ход
        private int currentPlayer = 1;

        // Состояние игры
        private bool gameFinished = false;

        // Защита от повторного ответа на вопрос
        private bool answerSelected = false;
        public FormGame()
        {
            InitializeComponent();

            dataGridViewBoard.Rows.Clear();
            dataGridViewBoard.Rows.Add(5);


            SetupBoardNumbers();
            SetupBoardStyle();
            InitializeMenuEvents();

            StartQuestionTimer();

        }


        public FormGame(int playersCount, string player1Name, string player2Name) : this()
        {
            lblPlayer1Name.Text = player1Name;
            
            if(playersCount == 1)
            {
                pnlPlayer2.Visible = false;
            }
            else
            {
                pnlPlayer2.Visible = true;
                lblPlayer2Name.Text = player2Name;
            }
        }

        private void InitializeMenuEvents()
        {
            menuStripMain.ItemClicked += menuStripMain_ItemClicked;
        }

        private void SetupBoardNumbers()
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    int number;

                    if (row % 2 == 0)
                        number = row * 6 + col + 1;
                    else
                        number = row * 6 + (5 - col) + 1;

                    dataGridViewBoard.Rows[row].Cells[col].Value = number;
                }
            }
        }

        private void SetupBoardStyle()
        {
            // Общий стиль клеток
            dataGridViewBoard.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridViewBoard.DefaultCellStyle.Font =
                new Font("Georgia", 18, FontStyle.Bold | FontStyle.Italic);

            dataGridViewBoard.DefaultCellStyle.ForeColor =
                Color.FromArgb(113, 59, 53);

            dataGridViewBoard.DefaultCellStyle.BackColor =
                Color.FromArgb(235, 217, 184);

            dataGridViewBoard.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 172, 104);

            // Старт — клетка №1
            dataGridViewBoard.Rows[0].Cells[0].Style.BackColor =
                Color.FromArgb(107, 121, 80);

            dataGridViewBoard.Rows[0].Cells[0].Style.ForeColor =
                Color.White;

            // Бонусные клетки — №6, 12, 18, 24
            dataGridViewBoard.Rows[0].Cells[5].Style.BackColor =
                Color.FromArgb(166, 75, 67);

            dataGridViewBoard.Rows[1].Cells[0].Style.BackColor =
                Color.FromArgb(166, 75, 67);

            dataGridViewBoard.Rows[2].Cells[5].Style.BackColor =
                Color.FromArgb(166, 75, 67);

            dataGridViewBoard.Rows[3].Cells[0].Style.BackColor =
                Color.FromArgb(166, 75, 67);

            // Финиш — клетка №30
            dataGridViewBoard.Rows[4].Cells[5].Style.BackColor =
                Color.FromArgb(113, 59, 53);

            dataGridViewBoard.Rows[4].Cells[5].Style.ForeColor =
                Color.White;
        }
        private void StartQuestionTimer()
        {
            remainingTime = 30;
            lblTimer.Text = "Время: " + remainingTime + " сек.";
            timerQuestion.Start();
        }
        private void StopQuestionTimer()
        {
            timerQuestion.Stop();
        }

        private void timerQuestion_Tick(object sender, EventArgs e)
        {
            remainingTime--;
            lblTimer.Text = "Время: " + remainingTime + " сек.";

            if (remainingTime <= 0)
            {
                timerQuestion.Stop();
                MessageBox.Show("Время вышло!");
                lblTimer.Text = "Время закончилось!";
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
           
        }

        private void FormGame_Load(object sender, EventArgs e)
        {

        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int diceNumber = random.Next(1, 7);

            lblDice.Text = "Кубик: " + diceNumber;
        }

        private void dataGridViewBoard_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void menuStripMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Text)
            {
                case "Завершить игру":
                    FinishGameEarly();
                    break;

                case "Главное меню":
                    ReturnToMainMenu();
                    break;


                case "Правила":
                    OpenRules();
                    break;

                case "Рекорды":
                    OpenRecords();
                    break;

                case "Выход":
                    ExitGame();
                    break;
            }
        }

        private void FinishGameEarly()
        {
            timerQuestion.Stop();

            MessageBox.Show(
                "Игра завершена досрочно. Подведение итогов будет доступно после реализации игровой логики.",
                "Завершение игры",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ReturnToMainMenu()
        {
            MainMenuForm menu = Application.OpenForms
                .OfType<MainMenuForm>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
                this.Close();
            }
        }


        private void OpenRules()
        {
            using (RulesForm rules = new RulesForm())
            {
                rules.ShowDialog(this);
            }
        }


        private void OpenRecords()
        {
            using (RecordsForm records = new RecordsForm())
            {
                records.ShowDialog(this);
            }
        }


        private void ExitGame()
        {
            Application.Exit();
        }


        private void OpenResults(string winner, int player1Score, int player2Score)
        {
            timerQuestion.Stop();

            ResultsForm results = new ResultsForm(
                winner,
                player1Score,
                player2Score
            );

            results.Show();
            this.Hide();
        }
    }
}
