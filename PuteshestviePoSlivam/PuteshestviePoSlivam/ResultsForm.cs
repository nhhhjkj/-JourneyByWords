using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuteshestviePoSlivam
{
    public partial class ResultsForm : Form
    {
        public ResultsForm(string winner, int player1Score, int player2Score)
        {
            InitializeComponent();

            lblWinnerName.Text = winner;

            lblPlayer1Result.Text =
                "Игрок 1 — " + player1Score + " очков";

            lblPlayer2Result.Text =
                "Игрок 2 — " + player2Score + " очков";
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            MainMenuForm menu = new MainMenuForm();
            menu.Show();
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
