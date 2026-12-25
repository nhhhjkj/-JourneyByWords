using System;
using System.Linq;
using System.Windows.Forms;

namespace PuteshestviePoSlivam
{
    public partial class ResultsForm : Form
    {

        public ResultsForm(string winner, int player1Score, int player2Score, int count)
        {
            InitializeComponent();

            lblWinnerName.Text = winner;
            lblPlayer1Result.Text = $"Игрок 1 — {player1Score} очков";

            if (count == 2)
            {
                lblPlayer2Result.Visible = true;
                lblPlayer2Result.Text = $"Игрок 2 — {player2Score} очков";
            }
            else
            {
                lblPlayer2Result.Visible = false;
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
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

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            FormGame game = new FormGame();
            game.Show();
            this.Close();
        }

        private void pnlResults_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
