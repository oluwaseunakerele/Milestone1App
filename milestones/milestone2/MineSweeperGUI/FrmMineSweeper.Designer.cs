namespace MineSweeperGUI
{
    partial class FrmMineSweeper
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
            pnlBoard = new Panel();
            lblStartTime = new Label();
            lblStartTimeDisplay = new Label();
            lblScore = new Label();
            lblScoreDisplay = new Label();
            lblRewards = new Label();
            btnRewardsDisplay = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            gameToolStripMenuItem = new ToolStripMenuItem();
            newGameToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBoard
            // 
            pnlBoard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBoard.Location = new Point(12, 54);
            pnlBoard.Name = "pnlBoard";
            pnlBoard.Size = new Size(650, 650);
            pnlBoard.TabIndex = 0;
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Font = new Font("Tempus Sans ITC", 15.75F, FontStyle.Italic);
            lblStartTime.Location = new Point(12, 24);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(105, 27);
            lblStartTime.TabIndex = 1;
            lblStartTime.Text = "Start Time:";
            // 
            // lblStartTimeDisplay
            // 
            lblStartTimeDisplay.AutoSize = true;
            lblStartTimeDisplay.Font = new Font("Tempus Sans ITC", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStartTimeDisplay.Location = new Point(123, 26);
            lblStartTimeDisplay.Name = "lblStartTimeDisplay";
            lblStartTimeDisplay.Size = new Size(45, 24);
            lblStartTimeDisplay.TabIndex = 2;
            lblStartTimeDisplay.Text = "start";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Tempus Sans ITC", 15.75F, FontStyle.Italic);
            lblScore.Location = new Point(542, 22);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(64, 27);
            lblScore.TabIndex = 6;
            lblScore.Text = "Score:";
            // 
            // lblScoreDisplay
            // 
            lblScoreDisplay.AutoSize = true;
            lblScoreDisplay.Font = new Font("Tempus Sans ITC", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScoreDisplay.Location = new Point(612, 24);
            lblScoreDisplay.Name = "lblScoreDisplay";
            lblScoreDisplay.Size = new Size(51, 24);
            lblScoreDisplay.TabIndex = 7;
            lblScoreDisplay.Text = "score";
            // 
            // lblRewards
            // 
            lblRewards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRewards.AutoSize = true;
            lblRewards.Font = new Font("Tempus Sans ITC", 15.75F, FontStyle.Italic);
            lblRewards.Location = new Point(251, 730);
            lblRewards.Name = "lblRewards";
            lblRewards.Size = new Size(88, 27);
            lblRewards.TabIndex = 9;
            lblRewards.Text = "Rewards:";
            // 
            // btnRewardsDisplay
            // 
            btnRewardsDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnRewardsDisplay.AutoSize = true;
            btnRewardsDisplay.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRewardsDisplay.FlatStyle = FlatStyle.Flat;
            btnRewardsDisplay.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRewardsDisplay.Location = new Point(345, 729);
            btnRewardsDisplay.Name = "btnRewardsDisplay";
            btnRewardsDisplay.Size = new Size(32, 32);
            btnRewardsDisplay.TabIndex = 10;
            btnRewardsDisplay.Text = "0";
            btnRewardsDisplay.UseVisualStyleBackColor = true;
            btnRewardsDisplay.Click += UseRewards_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, gameToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(675, 24);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, loadToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(180, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += SaveGame_Click;
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.Size = new Size(180, 22);
            loadToolStripMenuItem.Text = "Load";
            loadToolStripMenuItem.Click += LoadGame_Click;
            // 
            // gameToolStripMenuItem
            // 
            gameToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newGameToolStripMenuItem });
            gameToolStripMenuItem.Name = "gameToolStripMenuItem";
            gameToolStripMenuItem.Size = new Size(50, 20);
            gameToolStripMenuItem.Text = "Game";
            // 
            // newGameToolStripMenuItem
            // 
            newGameToolStripMenuItem.Name = "newGameToolStripMenuItem";
            newGameToolStripMenuItem.Size = new Size(132, 22);
            newGameToolStripMenuItem.Text = "New Game";
            newGameToolStripMenuItem.Click += BtnNewGame_Click;
            // 
            // FrmMineSweeper
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 782);
            Controls.Add(btnRewardsDisplay);
            Controls.Add(lblRewards);
            Controls.Add(lblScoreDisplay);
            Controls.Add(lblScore);
            Controls.Add(lblStartTimeDisplay);
            Controls.Add(lblStartTime);
            Controls.Add(pnlBoard);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMineSweeper";
            Text = "MineSweeper";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBoard;
        private Label lblStartTime;
        private Label lblStartTimeDisplay;
        private Label label3;
        private Label label4;
        private Label lblScore;
        private Label lblScoreDisplay;
        private Label lblRewards;
        private Button btnRewardsDisplay;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private ToolStripMenuItem gameToolStripMenuItem;
        private ToolStripMenuItem newGameToolStripMenuItem;
    }
}