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
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }
        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }
        private void ShowModeSelection()
        {
            btnNewGame.Visible = false;
            btnRules.Visible = false;
            btnRecords.Visible = false;
            btnExit.Visible = false;

            btnOnePlayer.Visible = true;
            btnTwoPlayers.Visible = true;
            btnBack.Visible = true;

            lblMenuTitle.Text = "ВЫБЕРИТЕ РЕЖИМ ИГРЫ";
        }

        private void btnOnePlayer_Click(object sender, EventArgs e)
        {
            FormGame game = new FormGame();
            game.Show();
            this.Hide();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            ShowModeSelection();

        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            RulesForm rules = new RulesForm();
            rules.ShowDialog();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            RecordsForm records = new RecordsForm();
            records.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowModeSelection();
        }

        private void btnTwoPlayers_Click(object sender, EventArgs e)
        {
            FormGame game = new FormGame();
            game.Show();
            this.Hide();
        }

        private void lblMenuTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
