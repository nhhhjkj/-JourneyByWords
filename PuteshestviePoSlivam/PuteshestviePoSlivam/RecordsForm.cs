using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace PuteshestviePoSlivam
{
    public partial class RecordsForm : Form
    {
        public RecordsForm()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            dgvRecords.Rows.Clear();

            string recordsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "results.json"
            );

            if (!File.Exists(recordsPath))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(recordsPath);
                if (string.IsNullOrWhiteSpace(json))
                    return;

                var records = JsonSerializer.Deserialize<List<FormGame.GameRecord>>(json);
                if (records == null || records.Count == 0)
                    return;

                // Сортируем по количеству баллов (по убыванию)
                var sortedRecords = records
                    .OrderByDescending(r => r.Score)
                    .ToList();

                int place = 1;
                foreach (var rec in sortedRecords)
                {
                    dgvRecords.Rows.Add(
                        place++,
                        rec.Date,
                        rec.PlayerName,
                        rec.Score
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке рекордов: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
