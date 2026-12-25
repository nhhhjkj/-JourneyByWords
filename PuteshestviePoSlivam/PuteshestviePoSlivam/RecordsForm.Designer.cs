namespace PuteshestviePoSlivam
{
    partial class RecordsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblRecordsTitle = new Label();
            dgvRecords = new DataGridView();
            ColPlace = new DataGridViewTextBoxColumn();
            ColDate = new DataGridViewTextBoxColumn();
            ColPlayer = new DataGridViewTextBoxColumn();
            ColScore = new DataGridViewTextBoxColumn();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            SuspendLayout();
            // 
            // lblRecordsTitle
            // 
            lblRecordsTitle.AutoSize = true;
            lblRecordsTitle.Font = new Font("Georgia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRecordsTitle.ForeColor = Color.FromArgb(240, 233, 214);
            lblRecordsTitle.Location = new Point(97, 20);
            lblRecordsTitle.Name = "lblRecordsTitle";
            lblRecordsTitle.Size = new Size(362, 34);
            lblRecordsTitle.TabIndex = 0;
            lblRecordsTitle.Text = "ТАБЛИЦА РЕКОРДОВ";
            lblRecordsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.BackgroundColor = Color.FromArgb(235, 217, 184);
            dgvRecords.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(113, 59, 53);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(240, 233, 214);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.Columns.AddRange(new DataGridViewColumn[] { ColPlace, ColDate, ColPlayer, ColScore });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 217, 184);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.SaddleBrown;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecords.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecords.GridColor = Color.FromArgb(196, 154, 82);
            dgvRecords.Location = new Point(30, 90);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(540, 470);
            dgvRecords.TabIndex = 1;
            // 
            // ColPlace
            // 
            ColPlace.HeaderText = "Место";
            ColPlace.Name = "ColPlace";
            ColPlace.ReadOnly = true;
            ColPlace.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDate
            // 
            ColDate.HeaderText = "Дата";
            ColDate.Name = "ColDate";
            ColDate.ReadOnly = true;
            ColDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPlayer
            // 
            ColPlayer.HeaderText = "Игрок";
            ColPlayer.Name = "ColPlayer";
            ColPlayer.ReadOnly = true;
            ColPlayer.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColScore
            // 
            ColScore.HeaderText = "Очки";
            ColScore.Name = "ColScore";
            ColScore.ReadOnly = true;
            ColScore.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(113, 59, 53);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBack.ForeColor = Color.FromArgb(240, 233, 214);
            btnBack.Location = new Point(177, 583);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(250, 40);
            btnBack.TabIndex = 2;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // RecordsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 70, 56);
            ClientSize = new Size(584, 661);
            Controls.Add(btnBack);
            Controls.Add(dgvRecords);
            Controls.Add(lblRecordsTitle);
            ForeColor = SystemColors.ControlLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RecordsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Рекорды";
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRecordsTitle;
        private DataGridView dgvRecords;
        private DataGridViewTextBoxColumn ColPlace;
        private DataGridViewTextBoxColumn ColDate;
        private DataGridViewTextBoxColumn ColPlayer;
        private DataGridViewTextBoxColumn ColScore;
        private Button btnBack;
    }
}