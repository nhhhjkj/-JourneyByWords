namespace PuteshestviePoSlivam
{
    partial class RulesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RulesForm));
            lblRulesTitle = new Label();
            rtbRules = new RichTextBox();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblRulesTitle
            // 
            lblRulesTitle.AutoSize = true;
            lblRulesTitle.Font = new Font("Georgia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRulesTitle.ForeColor = Color.FromArgb(240, 233, 214);
            lblRulesTitle.Location = new Point(227, 43);
            lblRulesTitle.Name = "lblRulesTitle";
            lblRulesTitle.Size = new Size(283, 34);
            lblRulesTitle.TabIndex = 0;
            lblRulesTitle.Text = "ПРАВИЛА ИГРЫ";
            lblRulesTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rtbRules
            // 
            rtbRules.BackColor = Color.FromArgb(235, 217, 184);
            rtbRules.BorderStyle = BorderStyle.None;
            rtbRules.DetectUrls = false;
            rtbRules.Font = new Font("Segoe UI", 12F);
            rtbRules.ForeColor = Color.FromArgb(48, 30, 24);
            rtbRules.Location = new Point(32, 98);
            rtbRules.Name = "rtbRules";
            rtbRules.ReadOnly = true;
            rtbRules.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbRules.Size = new Size(740, 320);
            rtbRules.TabIndex = 1;
            rtbRules.Text = resources.GetString("rtbRules.Text");
            rtbRules.TextChanged += rtbRules_TextChanged;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(113, 59, 53);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBack.ForeColor = Color.FromArgb(240, 233, 214);
            btnBack.Location = new Point(275, 435);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(250, 40);
            btnBack.TabIndex = 2;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // RulesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 70, 56);
            ClientSize = new Size(784, 485);
            Controls.Add(btnBack);
            Controls.Add(rtbRules);
            Controls.Add(lblRulesTitle);
            ForeColor = SystemColors.ControlDarkDark;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(600, 400);
            Name = "RulesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Правила игры";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRulesTitle;
        private RichTextBox rtbRules;
        private Button btnBack;
    }
}