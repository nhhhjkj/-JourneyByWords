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

        private List<Question> questions = new List<Question>();
        private List<Question> currentDifficultyQuestions = new List<Question>();

        private int remainingTime = 30;

        private Random random = new Random();

        //Индекс предыдущего вопроса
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

        private void InitializeQuestions()
        {
            // Очищаем старый список вопросов
            questions.Clear();

            // Получаем путь к JSON-файлу
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "questions.json"
            );

            // Проверяем, существует ли файл
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл questions.json не найден!");
                return;
            }

            try
            {
                // Читаем содержимое файла
                string json = File.ReadAllText(filePath);

                // Преобразуем JSON в список вопросов
                questions = JsonSerializer.Deserialize<List<Question>>(json);

                

                // Проверяем, загрузились ли вопросы
                if (questions == null || questions.Count == 0)
                {
                    MessageBox.Show("В файле нет вопросов!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки вопросов: " + ex.Message
                );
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


            // Бонусные клетки — №6, 12, 18, 24

            int[] bonusCells = { 6, 12, 18, 24 };

            foreach (int cell in bonusCells)
            {
                int row = (cell - 1) / 6;
                int column = (cell - 1) % 6;

                if (row % 2 == 1)
                    column = 5 - column;

                dataGridViewBoard.Rows[0].Cells[5].Style.BackColor =
                 Color.FromArgb(166, 75, 67);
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
            if (askInOset)
            {
                options.Add(selectedQuestion.RusWord);
            }
            else
            {
                options.Add(selectedQuestion.OsetWord);
            }

            // Получаем неправильные ответы из других вопросов
            List<Question> otherQuestions = currentDifficultyQuestions
            .Where(q => q != selectedQuestion)
            .ToList();

            // Если вопросов меньше четырёх, вариантов пока недостаточно
            if (otherQuestions.Count < 3)
            {
                MessageBox.Show(
                    "Для формирования четырёх вариантов нужно минимум четыре разных слова."
                );

                return null;
            }

            // Перемешиваем другие вопросы
            for (int i = otherQuestions.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                Question temp = otherQuestions[i];
                otherQuestions[i] = otherQuestions[j];
                otherQuestions[j] = temp;
            }

            // Добавляем три неправильных ответа
            for (int i = 0; i < 3; i++)
            {
                if (askInOset)
                {
                    options.Add(otherQuestions[i].RusWord);
                }
                else
                {
                    options.Add(otherQuestions[i].OsetWord);
                }
            }

            // Перемешиваем все четыре варианта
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

                MessageBox.Show("Время вышло! Очко не начисляется.");

                waitingForAnswer = false;

                UpdatePlayerPositions();


                if (playersCount == 2)
                {
                    currentPlayer = currentPlayer == 1 ? 2 : 1;
                    lblCurrentTurn.Text = "Ход игрока " + currentPlayer;
                }

                pnlQuestion.Visible = false;
                btnRollDice.Enabled = true;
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
            // Проверяем, закончилась ли игра
            if (gameFinished)
            {
                MessageBox.Show("Игра уже завершена!");
                return;
            }

            // Проверяем, отвечает ли игрок на вопрос
            if (waitingForAnswer)
            {
                MessageBox.Show("Сначала ответьте на задание!");
                return;
            }

            // Бросаем кубик
            diceNumber = random.Next(1, 7);

            lblDice.Text = "Кубик: " + diceNumber;

            // Определяем будущую позицию игрока
            if (currentPlayer == 1)
            {
                targetPosition = Math.Min(player1Position + diceNumber, 30);
            }
            else
            {
                targetPosition = Math.Min(player2Position + diceNumber, 30);
            }

            // Запоминаем, что теперь нужно ответить
            waitingForAnswer = true;

            // Показываем задание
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
            string difficulty = GetDifficultyByPosition(targetPosition);

            currentDifficultyQuestions = questions
                .Where(q => q.Difficulty == difficulty)
                .ToList();

            if (currentDifficultyQuestions.Count < 4)
            {
                MessageBox.Show(
                    "Для этого уровня сложности необходимо минимум 4 слова!"
                );

                waitingForAnswer = false;
                pnlQuestion.Visible = false;
                return;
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

            askInOset = random.Next(2) == 0;

            string[] answerOptions = GetAnswerOptions(currentQuestion);

            if (answerOptions == null)
            {
                waitingForAnswer = false;
                pnlQuestion.Visible = false;
                return;
            }

            pnlQuestion.Visible = true;

            if (askInOset)
            {
                lblQuestion.Text =
                    "Выберите русский перевод слова:\n«" +
                    currentQuestion.OsetWord + "»";

                correctAnswer = currentQuestion.RusWord;
            }
            else
            {
                lblQuestion.Text =
                    "Выберите осетинское слово для перевода:\n«" +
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

            btnRollDice.Enabled = false;
            StartQuestionTimer();
        }

        private void InitializeAnswerEvents()
        {
            lblAnswer1.Click += Answer_Click;
            lblAnswer2.Click += Answer_Click;
            lblAnswer3.Click += Answer_Click;
            lblAnswer4.Click += Answer_Click;
        }

        //Bозвращает количество очков в зависимости от сложности вопроса.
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
                    return 0;
            }
        }

        //Попал ли игрок на бонусную клетку.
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
                // Определяем сложность вопроса
                string difficulty = GetDifficultyByPosition(targetPosition);

                // Начисляем основные баллы
                int points = GetPointsByDifficulty(difficulty);

                // Проверяем бонусную клетку
                int bonusPoints = GetBonusPoints(targetPosition);

                int totalPoints = points + bonusPoints;

                // Начисляем баллы и перемещаем игрока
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

                MessageBox.Show(
                    "Правильно!\n" +
                    "Основные баллы: " + points + "\n" +
                    "Бонусные баллы: " + bonusPoints + "\n" +
                    "Всего получено: " + totalPoints
                );
            }
            else
            {
                // При неправильном ответе позиция не меняется
                MessageBox.Show(
                    "Неправильно!\nПравильный ответ: " + correctAnswer
                );
            }

            // Завершаем обработку вопроса
            waitingForAnswer = false;
            pnlQuestion.Visible = false;

            // Обновляем информацию об игроках
            UpdatePlayerPositions();

            // Проверяем достижение финиша
            if (currentPlayer == 1 && player1Position >= 30)
            {
                if (playersCount == 1)
                {
                    gameFinished = true;
                    OpenResults(lblPlayer1Name.Text, player1Score, player2Score);
                    return;
                }
            }

            if (currentPlayer == 2 && player2Position >= 30)
            {
                if (playersCount == 2)
                {
                    gameFinished = true;
                    OpenResults(lblPlayer2Name.Text, player1Score, player2Score);
                    return;
                }
            }

            // Если игра на двоих, передаём ход
            if (playersCount == 2)
            {
                // Если первый игрок уже финишировал,
                // второй продолжает играть
                if (player1Position >= 30)
                {
                    currentPlayer = 2;
                }
                else if (player2Position >= 30)
                {
                    currentPlayer = 1;
                }
                else
                {
                    currentPlayer = currentPlayer == 1 ? 2 : 1;
                }

                lblCurrentTurn.Text = "Ход игрока " + currentPlayer;
            }

            // Разрешаем следующий бросок
            btnRollDice.Enabled = true;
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
            // Останавливаем таймер и текущий вопрос
            StopQuestionTimer();
            waitingForAnswer = false;
            pnlQuestion.Visible = false;

            // Отмечаем, что игра завершена
            gameFinished = true;

            string winner;

            if (playersCount == 1)
            {
                winner = lblPlayer1Name.Text;
            }
            else if (player1Score > player2Score)
            {
                winner = lblPlayer1Name.Text;
            }
            else if (player2Score > player1Score)
            {
                winner = lblPlayer2Name.Text;
            }
            else
            {
                winner = "Ничья";
            }

            // Открываем окно итогов
            OpenResults(winner, player1Score, player2Score);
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
