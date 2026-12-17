namespace WF_XPoker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ScoreLable = new Label();
            DiscardButton = new Button();
            PlayButton = new Button();
            QuitButton = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            PlaysLabel = new Label();
            DiscardsLabel = new Label();
            StatusLabel = new Label();
            RoundLabel = new Label();
            TargetLabel = new Label();
            PredictedLabel = new Label();
            SuspendLayout();
            // 
            // ScoreLable
            // 
            ScoreLable.AutoSize = true;
            ScoreLable.BackColor = Color.Transparent;
            ScoreLable.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            ScoreLable.ForeColor = Color.Gold;
            ScoreLable.Location = new Point(15, 47);
            ScoreLable.Name = "ScoreLable";
            ScoreLable.Size = new Size(84, 32);
            ScoreLable.TabIndex = 1;
            ScoreLable.Text = "Score:";
            // 
            // DiscardButton
            // 
            DiscardButton.Anchor = AnchorStyles.Bottom;
            DiscardButton.BackColor = Color.FromArgb(255, 128, 0);
            DiscardButton.Cursor = Cursors.Hand;
            DiscardButton.FlatAppearance.BorderSize = 0;
            DiscardButton.FlatStyle = FlatStyle.Flat;
            DiscardButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            DiscardButton.ForeColor = Color.White;
            DiscardButton.Location = new Point(340, 400);
            DiscardButton.Name = "DiscardButton";
            DiscardButton.Size = new Size(120, 44);
            DiscardButton.TabIndex = 3;
            DiscardButton.Text = "Discard";
            DiscardButton.UseVisualStyleBackColor = false;
            DiscardButton.Click += DiscardButton_Click;
            // 
            // PlayButton
            // 
            PlayButton.Anchor = AnchorStyles.Bottom;
            PlayButton.BackColor = Color.FromArgb(0, 192, 0);
            PlayButton.Cursor = Cursors.Hand;
            PlayButton.FlatAppearance.BorderSize = 0;
            PlayButton.FlatStyle = FlatStyle.Flat;
            PlayButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            PlayButton.ForeColor = Color.White;
            PlayButton.Location = new Point(190, 400);
            PlayButton.Name = "PlayButton";
            PlayButton.Size = new Size(130, 44);
            PlayButton.TabIndex = 4;
            PlayButton.Text = "Start round";
            PlayButton.UseVisualStyleBackColor = false;
            PlayButton.Click += PlayButton_Click;
            // 
            // QuitButton
            // 
            QuitButton.Anchor = AnchorStyles.Bottom;
            QuitButton.BackColor = Color.FromArgb(192, 0, 0);
            QuitButton.Cursor = Cursors.Hand;
            QuitButton.FlatAppearance.BorderSize = 0;
            QuitButton.FlatStyle = FlatStyle.Flat;
            QuitButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            QuitButton.ForeColor = Color.White;
            QuitButton.Location = new Point(490, 400);
            QuitButton.Name = "QuitButton";
            QuitButton.Size = new Size(120, 44);
            QuitButton.TabIndex = 5;
            QuitButton.Text = "Quit";
            QuitButton.UseVisualStyleBackColor = false;
            QuitButton.Click += QuitButton_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.Green;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Location = new Point(40, 125);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(10);
            flowLayoutPanel1.Size = new Size(720, 170);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.WrapContents = false;
            // 
            // PlaysLabel
            // 
            PlaysLabel.AutoSize = true;
            PlaysLabel.BackColor = Color.Transparent;
            PlaysLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            PlaysLabel.ForeColor = Color.White;
            PlaysLabel.Location = new Point(15, 9);
            PlaysLabel.Name = "PlaysLabel";
            PlaysLabel.Size = new Size(66, 28);
            PlaysLabel.TabIndex = 7;
            PlaysLabel.Text = "Plays:";
            // 
            // DiscardsLabel
            // 
            DiscardsLabel.AutoSize = true;
            DiscardsLabel.BackColor = Color.Transparent;
            DiscardsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DiscardsLabel.ForeColor = Color.White;
            DiscardsLabel.Location = new Point(151, 9);
            DiscardsLabel.Name = "DiscardsLabel";
            DiscardsLabel.Size = new Size(97, 28);
            DiscardsLabel.TabIndex = 8;
            DiscardsLabel.Text = "Discards:";
            // 
            // StatusLabel
            // 
            StatusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            StatusLabel.Font = new Font("Segoe UI", 10F);
            StatusLabel.ForeColor = Color.White;
            StatusLabel.Location = new Point(40, 305);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(720, 80);
            StatusLabel.TabIndex = 14;
            // 
            // RoundLabel
            // 
            RoundLabel.AutoSize = true;
            RoundLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            RoundLabel.ForeColor = Color.White;
            RoundLabel.Location = new Point(300, 9);
            RoundLabel.Name = "RoundLabel";
            RoundLabel.Size = new Size(78, 28);
            RoundLabel.TabIndex = 15;
            RoundLabel.Text = "Round:";
            // 
            // TargetLabel
            // 
            TargetLabel.AutoSize = true;
            TargetLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            TargetLabel.ForeColor = Color.White;
            TargetLabel.Location = new Point(300, 50);
            TargetLabel.Name = "TargetLabel";
            TargetLabel.Size = new Size(77, 28);
            TargetLabel.TabIndex = 17;
            TargetLabel.Text = "Target:";
            // 
            // PredictedLabel
            // 
            PredictedLabel.AutoSize = true;
            PredictedLabel.Font = new Font("Segoe UI", 11F);
            PredictedLabel.ForeColor = Color.LightGreen;
            PredictedLabel.Location = new Point(15, 90);
            PredictedLabel.Name = "PredictedLabel";
            PredictedLabel.Size = new Size(92, 25);
            PredictedLabel.TabIndex = 18;
            PredictedLabel.Text = "Expected:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 0);
            ClientSize = new Size(800, 470);
            Controls.Add(PredictedLabel);
            Controls.Add(TargetLabel);
            Controls.Add(RoundLabel);
            Controls.Add(StatusLabel);
            Controls.Add(DiscardsLabel);
            Controls.Add(PlaysLabel);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(QuitButton);
            Controls.Add(PlayButton);
            Controls.Add(DiscardButton);
            Controls.Add(ScoreLable);
            MinimumSize = new Size(816, 509);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "XPoker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label ScoreLable;
        private Button DiscardButton;
        private Button PlayButton;
        private Button QuitButton;
        private Label DiscardsLabel;
        private Label PlaysLabel;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label StatusLabel;
        private Label RoundLabel;
        private Label TargetLabel;
        private Label PredictedLabel;
    }
}
