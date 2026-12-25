using System;
using System.Windows.Forms;

namespace PuteshestviePoSlivam
{
    public partial class MainMenuForm : Form
    {
        private int selectedPlayerCount = 0;

        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void ShowMainButtons()
        {
            selectedPlayerCount = 0;

            btnOnePlayer.Visible = false;
            btnTwoPlayers.Visible = false;
            btnBack.Visible = false;
            pnlNameEnpty.Visible = false;

            btnNewGame.Visible = true;
            btnRules.Visible = true;
            btnRecords.Visible = true;
            btnExit.Visible = true;

            lblMenuTitle.Text = "ПУТЕШЕСТВИЕ ПО СЛОВАМ";
        }

        private void ShowModeSelection()
        {
            selectedPlayerCount = 0;

            btnNewGame.Visible = false;
            btnRules.Visible = false;
            btnRecords.Visible = false;
            btnExit.Visible = false;
            pnlNameEnpty.Visible = false;

            btnOnePlayer.Visible = true;
            btnTwoPlayers.Visible = true;
            btnBack.Visible = true;

            lblMenuTitle.Text = "ВЫБЕРИТЕ РЕЖИМ ИГРЫ";
        }

        private void ShowNameEntry()
        {
            btnOnePlayer.Visible = false;
            btnTwoPlayers.Visible = false;
            btnBack.Visible = false;

            pnlNameEnpty.Visible = true;
            pnlNameEnpty.BringToFront();

            if (selectedPlayerCount == 1)
            {
                lblPlayer1Name.Visible = true;
                textBoxPlayer1Name.Visible = true;

                lblPlayer2Name.Visible = false;
                textBoxPlayer2Name.Visible = false;
            }
            else if (selectedPlayerCount == 2)
            {
                lblPlayer1Name.Visible = true;
                textBoxPlayer1Name.Visible = true;

                lblPlayer2Name.Visible = true;
                textBoxPlayer2Name.Visible = true;
            }
        }

        private void btnOnePlayer_Click(object sender, EventArgs e)
        {
            selectedPlayerCount = 1;
            ShowNameEntry();
        }

        private void btnTwoPlayers_Click(object sender, EventArgs e)
        {
            selectedPlayerCount = 2;
            ShowNameEntry();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            ShowModeSelection();
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            using (RulesForm rules = new RulesForm())
            {
                rules.ShowDialog(this);
            }
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            using (RecordsForm records = new RecordsForm())
            {
                records.ShowDialog(this);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            textBoxPlayer1Name.Clear();
            textBoxPlayer2Name.Clear();
            ShowMainButtons();
        }

        private void lblMenuTitle_Click(object sender, EventArgs e)
        {
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBackToMode_Click(object sender, EventArgs e)
        {
            textBoxPlayer1Name.Clear();
            textBoxPlayer2Name.Clear();
            ShowModeSelection();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            string player1Name = textBoxPlayer1Name.Text.Trim();
            string player2Name = textBoxPlayer2Name.Text.Trim();

            if (string.IsNullOrWhiteSpace(player1Name))
            {
                MessageBox.Show("Введите имя первого игрока.");
                textBoxPlayer1Name.Focus();
                return;
            }

            if (selectedPlayerCount == 2 && string.IsNullOrWhiteSpace(player2Name))
            {
                MessageBox.Show("Введите имя второго игрока.");
                textBoxPlayer2Name.Focus();
                return;
            }

            if (selectedPlayerCount == 1)
            {
                player2Name = "";
            }

            FormGame game = new FormGame(
                selectedPlayerCount,
                player1Name,
                player2Name
            );

            game.Show();
            this.Hide();
        }
    }
}
