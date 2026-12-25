using System.Text.Json;


namespace PuteshestviePoSlivam
{
    public partial class FormGame : Form
    {
        public class Question
        {
            public string OsetWord { get; set; }
            public string RusWord { get; set; }
            public string Difficulty { get; set; }
        }

        public class GameRecord
        {
            public string Date { get; set; }
            public string PlayerName { get; set; }
            public int Score { get; set; }
               
        }

        private List<Question> questions = new List<Question>();
        private List<Question> currentDifficultyQuestions = new List<Question>();

        private int remainingTime = 30;
        private int[,] boardNumbers = new int[5, 6];

        private Random random = new Random();

        // Индекс предыдущего вопроса
        private int lastQuestionIndex = -1;

        private int playersCount = 1;

        private int player1Position = 1;
        private int player2Position = 1;

        // Клетка, на которую игрок должен перейти после ответа
        private int targetPosition = 1;

        // Выпало на кубике
        private int diceNumber = 0;

        // Ожидается ли ответ на вопрос
        private bool waitingForAnswer = false;

        private int player1Score = 0;
        private int player2Score = 0;

        // Номер игрока, чей сейчас ход
        private int currentPlayer = 1;

        // Состояние игры
        private bool gameFinished = false;

        private string correctAnswer = "";
        private Question currentQuestion;
        private bool askInOset = true;

        public FormGame()
        {
            InitializeComponent();

            dataGridViewBoard.Rows.Clear();
            dataGridViewBoard.Rows.Add(5);

            SetupBoardNumbers();
            SetupBoardStyle();
            InitializeMenuEvents();
            InitializeAnswerEvents();
            InitializeQuestions();

            pnlQuestion.Visible = false;
        }

        public FormGame(int playersCount, string player1Name, string player2Name) : this()
        {
            lblPlayer1Name.Text = player1Name;
            this.playersCount = playersCount;

            if (playersCount == 1)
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


        private void StopAllTimers()
        {
            timerQuestion.Stop();
        }

        private void InitializeQuestions()
        {
            questions.Clear();

            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "questions.json"
            );

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл questions.json не найден!");
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                questions = JsonSerializer.Deserialize<List<Question>>(json);

                if (questions == null || questions.Count == 0)
                {
                    MessageBox.Show("В файле questions.json нет вопросов!");
                    questions = new List<Question>();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки вопросов: " + ex.Message);
            }
        }

        private void InitializeMenuEvents()
        {
            gameToolStripMenuItem.DropDownItemClicked += menuStripMain_ItemClicked;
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

                    boardNumbers[row, col] = number;
                    dataGridViewBoard.Rows[row].Cells[col].Value = number;
                }
            }
        }

        private void SetupBoardStyle()
        {
            dataGridViewBoard.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridViewBoard.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dataGridViewBoard.DefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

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

            // Финиш — клетка №30
            dataGridViewBoard.Rows[4].Cells[5].Style.BackColor =
                Color.FromArgb(113, 59, 53);
            dataGridViewBoard.Rows[4].Cells[5].Style.ForeColor =
                Color.White;

            // Бонусные клетки — №6, 12, 18, 24
            int[] bonusCells = { 6, 12, 18, 24 };

            foreach (int cell in bonusCells)
            {
                int row = (cell - 1) / 6;
                int column = (cell - 1) % 6;

                if (row % 2 == 1)
                    column = 5 - column;

                dataGridViewBoard.Rows[row].Cells[column].Style.BackColor =
                    Color.FromArgb(166, 75, 67);
                dataGridViewBoard.Rows[row].Cells[column].Style.ForeColor =
                    Color.White;
            }
        }

        private void ShuffleAnswers(string[] answers)
        {
            for (int i = answers.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                string temp = answers[i];
                answers[i] = answers[j];
                answers[j] = temp;
            }
        }

        private string[] GetAnswerOptions(Question selectedQuestion)
        {
            List<string> options = new List<string>();

            // Добавляем правильный ответ
            string correctText = askInOset ? selectedQuestion.RusWord : selectedQuestion.OsetWord;
            options.Add(correctText);

            // Берём неправильные варианты из текущего уровня сложности, а при нехватке — из общего списка
            List<Question> distractorPool = currentDifficultyQuestions
                .Where(q => q != selectedQuestion)
                .ToList();

            if (distractorPool.Count < 3)
            {
                distractorPool = questions
                    .Where(q => q != selectedQuestion)
                    .ToList();
            }

            if (distractorPool.Count < 3)
            {
                MessageBox.Show(
                    "В файле questions.json должно быть минимум 4 разных слова для формирования вариантов ответа."
                );
                return null;
            }

            for (int i = distractorPool.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Question temp = distractorPool[i];
                distractorPool[i] = distractorPool[j];
                distractorPool[j] = temp;
            }

            foreach (Question q in distractorPool)
            {
                string candidate = askInOset ? q.RusWord : q.OsetWord;
                if (!options.Contains(candidate))
                {
                    options.Add(candidate);
                }
                if (options.Count == 4)
                    break;
            }

            if (options.Count < 4)
            {
                MessageBox.Show("Недостаточно слов в questions.json для 4 вариантов ответа.");
                return null;
            }

            string[] result = options.ToArray();
            ShuffleAnswers(result);

            return result;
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

                MessageBox.Show("Время вышло! Игрок остаётся на прежней клетке, очки не начисляются.");

                waitingForAnswer = false;
                UpdatePlayerPositions();

                if (playersCount == 2)
                {
                    currentPlayer = currentPlayer == 1 ? 2 : 1;
                    lblCurrentTurn.Text = "Ход: игока " + currentPlayer;
                }

                pnlQuestion.Visible = false;
                btnRollDice.Enabled = true;
            }
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            if (gameFinished)
            {
                MessageBox.Show("Игра уже завершена!");
                return;
            }

            if (waitingForAnswer)
            {
                MessageBox.Show("Сначала ответьте на задание!");
                return;
            }

            // Бросаем кубик от 1 до 6
            diceNumber = random.Next(1, 7);
            lblDice.Text = "Кубик: " + diceNumber;

            // Определяем целевую клетку
            if (currentPlayer == 1)
            {
                targetPosition = Math.Min(player1Position + diceNumber, 30);
            }
            else
            {
                targetPosition = Math.Min(player2Position + diceNumber, 30);
            }

            waitingForAnswer = true;
            btnRollDice.Enabled = false;

            ShowQuestion();
        }

        private string GetDifficultyByPosition(int position)
        {
            if (position <= 10)
                return "Easy";

            if (position <= 20)
                return "Medium";

            return "Hard";
        }

        private void ShowQuestion()
        {
            if (questions == null || questions.Count == 0)
            {
                waitingForAnswer = false;
                btnRollDice.Enabled = true;
                MessageBox.Show("Список вопросов пуст!");
                return;
            }

            string difficulty = GetDifficultyByPosition(targetPosition);

            currentDifficultyQuestions = questions
                .Where(q => string.Equals(q.Difficulty, difficulty, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (currentDifficultyQuestions.Count == 0)
            {
                currentDifficultyQuestions = questions.ToList();
            }

            List<Question> availableQuestions = currentDifficultyQuestions;

            if (availableQuestions.Count > 1)
            {
                availableQuestions = availableQuestions
                    .Where(q => questions.IndexOf(q) != lastQuestionIndex)
                    .ToList();
            }

            int questionIndex = random.Next(availableQuestions.Count);
            currentQuestion = availableQuestions[questionIndex];
            lastQuestionIndex = questions.IndexOf(currentQuestion);

            // Случайное направление перевода
            askInOset = random.Next(2) == 0;

            string[] answerOptions = GetAnswerOptions(currentQuestion);

            if (answerOptions == null)
            {
                waitingForAnswer = false;
                pnlQuestion.Visible = false;
                btnRollDice.Enabled = true;
                return;
            }

            pnlQuestion.Visible = true;


            if (askInOset)
            {
                lblQuestion.Text = "Выберите русский перевод слова: «" +
                    currentQuestion.OsetWord + "»";

                correctAnswer = currentQuestion.RusWord;
            }
            else
            {
                lblQuestion.Text = "Выберите осетинское слово для перевода: «" +
                    currentQuestion.RusWord + "»";

                correctAnswer = currentQuestion.OsetWord;
            }

            lblAnswer1.Text = answerOptions[0];
            lblAnswer2.Text = answerOptions[1];
            lblAnswer3.Text = answerOptions[2];
            lblAnswer4.Text = answerOptions[3];

            lblAnswer1.Visible = true;
            lblAnswer2.Visible = true;
            lblAnswer3.Visible = true;
            lblAnswer4.Visible = true;

            StartQuestionTimer();
        }

        private void InitializeAnswerEvents()
        {
            lblAnswer1.Click += Answer_Click;
            lblAnswer2.Click += Answer_Click;
            lblAnswer3.Click += Answer_Click;
            lblAnswer4.Click += Answer_Click;
        }

        private int GetPointsByDifficulty(string difficulty)
        {
            switch (difficulty)
            {
                case "Easy":
                    return 10;

                case "Medium":
                    return 20;

                case "Hard":
                    return 30;

                default:
                    return 10;
            }
        }

        private bool IsBonusCell(int position)
        {
            return position == 6 ||
                   position == 12 ||
                   position == 18 ||
                   position == 24;
        }

        private int GetBonusPoints(int position)
        {
            if (IsBonusCell(position))
                return 10;

            return 0;
        }

        private void Answer_Click(object sender, EventArgs e)
        {
            if (!waitingForAnswer || gameFinished)
                return;

            Label selectedAnswer = sender as Label;
            if (selectedAnswer == null)
                return;

            StopQuestionTimer();

            if (selectedAnswer.Text == correctAnswer)
            {
                string difficulty = GetDifficultyByPosition(targetPosition);
                int points = GetPointsByDifficulty(difficulty);
                int bonusPoints = GetBonusPoints(targetPosition);
                int totalPoints = points + bonusPoints;

                if (currentPlayer == 1)
                {
                    player1Score += totalPoints;
                    player1Position = targetPosition;
                }
                else
                {
                    player2Score += totalPoints;
                    player2Position = targetPosition;
                }

                string bonusText = bonusPoints > 0 ? $"\nБонусная клетка: +{bonusPoints}" : "";
                MessageBox.Show(
                    "Правильно!\n" +
                    "Основные баллы: " + points +
                    bonusText +
                    "\nВсего получено: " + totalPoints
                );
            }
            else
            {
                MessageBox.Show(
                    "Неправильно! Игрок остаётся на прежней клетке.\nПравильный ответ: " + correctAnswer
                );
            }

            waitingForAnswer = false;
            pnlQuestion.Visible = false;

            UpdatePlayerPositions();

            // Игра завершается сразу, как только любой игрок достигает клетки 30
            if (player1Position >= 30)
            {
                gameFinished = true;
                SaveGameRecords();
                OpenResults(lblPlayer1Name.Text, player1Score,player2Score);
                return;
            }

            if (playersCount == 2 && player2Position >= 30)
            {
                gameFinished = true;
                SaveGameRecords();
                OpenResults(lblPlayer2Name.Text, player1Score, player2Score);
                return;
            }

            // Передача хода в режиме на двоих
            if (playersCount == 2)
            {
                currentPlayer = currentPlayer == 1 ? 2 : 1;
                lblCurrentTurn.Text = "Ход игрока: " + currentPlayer;
            }

            btnRollDice.Enabled = true;
        }

        private DataGridViewCell GetCellByPosition(int position)
        {
            int row = (position - 1) / 6;
            int column = (position - 1) % 6;

            if (row % 2 == 1)
            {
                column = 5 - column;
            }

            return dataGridViewBoard.Rows[row].Cells[column];
        }

        private void UpdatePlayerPositions()
        {
            // Восстанавливаем номера клеток из двумерного массива
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    int cellNum = boardNumbers[row, col];
                    string suffix = IsBonusCell(cellNum) ? " ★" : "";
                    dataGridViewBoard.Rows[row].Cells[col].Value = cellNum + suffix;
                }
            }

            // Обновляем панель статистики игроков
            lblPayer1Score.Text = "Очки: " + player1Score;
            lblPlayer1Position.Text = "Клетка: " + player1Position;

            if (playersCount == 2)
            {
                lblPayer2Score.Text = "Очки: " + player2Score;
                lblPlayer2Position.Text = "Клетка: " + player2Position;
            }

            // Отображаем фишки игроков на поле
            if (playersCount == 2 && player1Position == player2Position)
            {
                GetCellByPosition(player1Position).Value =
                    player1Position + "\n[И1 | И2]";
            }
            else
            {
                GetCellByPosition(player1Position).Value =
                    player1Position + "\n[И1]";

                if (playersCount == 2)
                {
                    GetCellByPosition(player2Position).Value =
                        player2Position + "\n[И2]";
                }
            }
        }

        private void SaveGameRecords()
        {
            try
            {
                string recordsPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "results.json"
                );

                List<GameRecord> records = new List<GameRecord>();

                if (File.Exists(recordsPath))
                {
                    string existingJson = File.ReadAllText(recordsPath);
                    if (!string.IsNullOrWhiteSpace(existingJson))
                    {
                        records = JsonSerializer.Deserialize<List<GameRecord>>(existingJson) ?? new List<GameRecord>();
                    }
                }

                string dateStr = DateTime.Now.ToString("dd.MM.yyyy HH:mm");


                records.Add(new GameRecord
                {
                    Date = dateStr,
                    PlayerName =lblPlayer1Name.Text,
                    Score = player1Score
                });

                if (playersCount == 2)
                {
                    records.Add(new GameRecord
                    {
                        Date = dateStr,
                        PlayerName = lblPlayer2Name.Text,
                        Score = player2Score
                    });
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(recordsPath, JsonSerializer.Serialize(records, options));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить рекорд: " + ex.Message);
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
            StopAllTimers();
            waitingForAnswer = false;
            pnlQuestion.Visible = false;
            gameFinished = true;

            string winner;

            if (playersCount == 1)
            {
                winner = lblPlayer1Name.Text;
            }
            else if (player1Score > player2Score)
            {
                winner = lblPlayer2Name.Text;
            }
            else if (player2Score > player1Score)
            {
                winner = lblPlayer2Name.Text;
            }
            else
            {
                winner = "Ничья";
            }

            SaveGameRecords();
            OpenResults(winner, player1Score, player2Score);
        }

        private void ReturnToMainMenu()
        {
            StopAllTimers();

            MainMenuForm menu = Application.OpenForms
                .OfType<MainMenuForm>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
            }
            else
            {
                new MainMenuForm().Show();
            }

            this.Close();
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
            StopAllTimers();
            Application.Exit();
        }

        private void OpenResults(string winner, int player1Score, int player2Score)
        {
            StopAllTimers();

            ResultsForm results = new ResultsForm(
                winner,
                player1Score,
                player2Score,
                playersCount
            );

            results.Show();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopAllTimers();
            base.OnFormClosed(e);
        }
    }
}
