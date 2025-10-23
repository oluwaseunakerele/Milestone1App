namespace MineSweeperGUI
{
    partial class FrmSettings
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
            lblSize = new Label();
            btnPlay = new Button();
            lblDifficulty = new Label();
            trkDifficulty = new TrackBar();
            lblSizeDisplay = new Label();
            lblDifficultyDisplay = new Label();
            trkSize = new TrackBar();
            btnLoad = new Button();
            ((System.ComponentModel.ISupportInitialize)trkDifficulty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).BeginInit();
            SuspendLayout();
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSize.Location = new Point(12, 25);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(38, 20);
            lblSize.TabIndex = 0;
            lblSize.Text = "Size:";
            // 
            // btnPlay
            // 
            btnPlay.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnPlay.Location = new Point(68, 170);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(75, 23);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += BtnPlay_Click;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblDifficulty.Location = new Point(12, 96);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(76, 20);
            lblDifficulty.TabIndex = 0;
            lblDifficulty.Text = "Difficulty:";
            // 
            // trkDifficulty
            // 
            trkDifficulty.LargeChange = 1;
            trkDifficulty.Location = new Point(12, 119);
            trkDifficulty.Maximum = 5;
            trkDifficulty.Minimum = 1;
            trkDifficulty.Name = "trkDifficulty";
            trkDifficulty.Size = new Size(319, 45);
            trkDifficulty.TabIndex = 2;
            trkDifficulty.Value = 1;
            trkDifficulty.ValueChanged += TrkDifficulty_ValChange;
            // 
            // lblSizeDisplay
            // 
            lblSizeDisplay.AutoSize = true;
            lblSizeDisplay.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblSizeDisplay.Location = new Point(56, 25);
            lblSizeDisplay.Name = "lblSizeDisplay";
            lblSizeDisplay.Size = new Size(17, 20);
            lblSizeDisplay.TabIndex = 0;
            lblSizeDisplay.Text = "5";
            // 
            // lblDifficultyDisplay
            // 
            lblDifficultyDisplay.AutoSize = true;
            lblDifficultyDisplay.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblDifficultyDisplay.Location = new Point(94, 96);
            lblDifficultyDisplay.Name = "lblDifficultyDisplay";
            lblDifficultyDisplay.Size = new Size(15, 20);
            lblDifficultyDisplay.TabIndex = 0;
            lblDifficultyDisplay.Text = "1";
            // 
            // trkSize
            // 
            trkSize.Location = new Point(12, 48);
            trkSize.Maximum = 20;
            trkSize.Minimum = 5;
            trkSize.Name = "trkSize";
            trkSize.Size = new Size(319, 45);
            trkSize.TabIndex = 1;
            trkSize.Value = 5;
            trkSize.ValueChanged += TrkSize_ValChange;
            // 
            // btnLoad
            // 
            btnLoad.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(196, 170);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += BtnLoad_Click;
            // 
            // FrmSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 212);
            Controls.Add(btnLoad);
            Controls.Add(trkSize);
            Controls.Add(lblDifficultyDisplay);
            Controls.Add(lblSizeDisplay);
            Controls.Add(trkDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(btnPlay);
            Controls.Add(lblSize);
            Name = "FrmSettings";
            Text = "New Game Settings";
            ((System.ComponentModel.ISupportInitialize)trkDifficulty).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSize;
        private Button btnPlay;
        private Label lblDifficulty;
        private TrackBar trkDifficulty;
        private Label lblSizeDisplay;
        private Label lblDifficultyDisplay;
        private TrackBar trkSize;
        private Button btnLoad;
    }
}