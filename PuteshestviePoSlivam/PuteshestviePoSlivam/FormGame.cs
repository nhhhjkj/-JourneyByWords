namespace PuteshestviePoSlivam
{
    public partial class FormGame : Form
    {
        private int remainingTime = 30;

        private Random random = new Random();

        private int playersCount = 1;

        private int player1Position = 1;
        private int player2Position = 1;

        private int player1Score = 0;
        private int player2Score = 0;

        // Номер игрока, чей сейчас ход
        private int currentPlayer = 1;

        // Состояние игры
        private bool gameFinished = false;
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
            this.playersCount = playersCount;
            
            if(playersCount == 1)
            {
                pnlPlayer2.Visible = false;
            }
            else
            {
                pnlPlayer2.Visible = true;
                lblPlayer2Name.Text = player2Name;
            }
            UpdatePlayerPositions();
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


            dataGridViewBoard.DefaultCellStyle.Alignment = 
                DataGridViewContentAlignment.MiddleCenter;

            dataGridViewBoard.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dataGridViewBoard.DefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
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
            // Проверяем, не закончилась ли игра
            if (gameFinished)
            {
                MessageBox.Show("Игра уже завершена!");
                return;
            }

            // Бросаем кубик
            int diceNumber = random.Next(1, 7);

            lblDice.Text = "Кубик: " + diceNumber;

            // Перемещаем первого игрока
            if (currentPlayer == 1)
            {
                player1Position += diceNumber;

                if (player1Position >= 30)
                {
                    player1Position = 30;
                    gameFinished = true;
                    UpdatePlayerPositions();

                    MessageBox.Show("Первый игрок победил!");
                    return;
                }

                MessageBox.Show(
                    "Ход первого игрока.\n" +
                    "Выпало: " + diceNumber +
                    "\nПозиция: " + player1Position
                );
            }
            // Перемещаем второго игрока
            else
            {
                player2Position += diceNumber;

                if (player2Position >= 30)
                {
                    player2Position = 30;
                    gameFinished = true;
                    UpdatePlayerPositions();
                    MessageBox.Show("Второй игрок победил!");
                    return;
                }

                MessageBox.Show(
                    "Ход второго игрока.\n" +
                    "Выпало: " + diceNumber +
                    "\nПозиция: " + player2Position
                );
            }
            UpdatePlayerPositions();

            // Передаём ход следующему игроку
            if (playersCount == 2)
            {
                if (currentPlayer == 1)
                {
                    currentPlayer = 2;
                }
                else
                {
                    currentPlayer = 1;
                }
            }
        }

        private DataGridViewCell GetCellByPosition(int position)
        {
            int row = (position - 1) / 6;
            int column = (position - 1) % 6;

            // Вторая и четвёртая строки нумеруются справа налево
            if (row % 2 == 1)
            {
                column = 5 - column;
            }

            return dataGridViewBoard.Rows[row].Cells[column];
        }

        private void UpdatePlayerPositions()
        {
            // Очищаем старые обозначения
            for (int i = 1; i <= 30; i++)
            {
                GetCellByPosition(i).Value = i.ToString();
            }

            // Первый игрок
            GetCellByPosition(player1Position).Value =
                player1Position + "\nИ1";

            // Второй игрок
            if (playersCount == 2)
            {
                if (player1Position == player2Position)
                {
                    GetCellByPosition(player1Position).Value =
                        player1Position + "\nИ1 | И2";
                }
                else
                {
                    GetCellByPosition(player2Position).Value =
                        player2Position + "\nИ2";
                }
            }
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
