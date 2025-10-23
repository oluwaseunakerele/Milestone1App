namespace MineSweeperGUI
{
    partial class frmHighScores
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            sortToolStripMenuItem = new ToolStripMenuItem();
            byNameToolStripMenuItem = new ToolStripMenuItem();
            byScoreToolStripMenuItem = new ToolStripMenuItem();
            byDateToolStripMenuItem = new ToolStripMenuItem();
            dgvHighScores = new DataGridView();
            btnFinish = new Button();
            lblHighScores = new Label();
            lblAvgTime = new Label();
            lblAvgTimeDisplay = new Label();
            lblAvgScore = new Label();
            lblAvgScoreDisplay = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHighScores).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, sortToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(546, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, loadToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(180, 22);
            saveToolStripMenuItem.Text = "Save";
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.Size = new Size(180, 22);
            loadToolStripMenuItem.Text = "Load";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // sortToolStripMenuItem
            // 
            sortToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { byNameToolStripMenuItem, byScoreToolStripMenuItem, byDateToolStripMenuItem });
            sortToolStripMenuItem.Name = "sortToolStripMenuItem";
            sortToolStripMenuItem.Size = new Size(40, 20);
            sortToolStripMenuItem.Text = "Sort";
            sortToolStripMenuItem.DropDownItemClicked += SortSubItem_Clicked;
            // 
            // byNameToolStripMenuItem
            // 
            byNameToolStripMenuItem.Name = "byNameToolStripMenuItem";
            byNameToolStripMenuItem.Size = new Size(180, 22);
            byNameToolStripMenuItem.Text = "By Name";
            // 
            // byScoreToolStripMenuItem
            // 
            byScoreToolStripMenuItem.Name = "byScoreToolStripMenuItem";
            byScoreToolStripMenuItem.Size = new Size(180, 22);
            byScoreToolStripMenuItem.Text = "By Score";
            // 
            // byDateToolStripMenuItem
            // 
            byDateToolStripMenuItem.Name = "byDateToolStripMenuItem";
            byDateToolStripMenuItem.Size = new Size(180, 22);
            byDateToolStripMenuItem.Text = "By Date";
            // 
            // dgvHighScores
            // 
            dgvHighScores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHighScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Tempus Sans ITC", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHighScores.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHighScores.Location = new Point(12, 47);
            dgvHighScores.Name = "dgvHighScores";
            dgvHighScores.Size = new Size(522, 273);
            dgvHighScores.TabIndex = 1;
            // 
            // btnFinish
            // 
            btnFinish.Anchor = AnchorStyles.Bottom;
            btnFinish.Location = new Point(236, 379);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(75, 23);
            btnFinish.TabIndex = 2;
            btnFinish.Text = "Finish";
            btnFinish.UseVisualStyleBackColor = true;
            btnFinish.Click += BtnFinish_Click;
            // 
            // lblHighScores
            // 
            lblHighScores.AutoSize = true;
            lblHighScores.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHighScores.Location = new Point(12, 24);
            lblHighScores.Name = "lblHighScores";
            lblHighScores.Size = new Size(86, 20);
            lblHighScores.TabIndex = 3;
            lblHighScores.Text = "High Scores";
            // 
            // lblAvgTime
            // 
            lblAvgTime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblAvgTime.AutoSize = true;
            lblAvgTime.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblAvgTime.Location = new Point(45, 348);
            lblAvgTime.Name = "lblAvgTime";
            lblAvgTime.Size = new Size(104, 20);
            lblAvgTime.TabIndex = 4;
            lblAvgTime.Text = "Average Time:";
            // 
            // lblAvgTimeDisplay
            // 
            lblAvgTimeDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblAvgTimeDisplay.AutoSize = true;
            lblAvgTimeDisplay.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblAvgTimeDisplay.Location = new Point(155, 348);
            lblAvgTimeDisplay.Name = "lblAvgTimeDisplay";
            lblAvgTimeDisplay.Size = new Size(57, 20);
            lblAvgTimeDisplay.TabIndex = 6;
            lblAvgTimeDisplay.Text = "00:00";
            // 
            // lblAvgScore
            // 
            lblAvgScore.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblAvgScore.AutoSize = true;
            lblAvgScore.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblAvgScore.Location = new Point(339, 348);
            lblAvgScore.Name = "lblAvgScore";
            lblAvgScore.Size = new Size(105, 20);
            lblAvgScore.TabIndex = 7;
            lblAvgScore.Text = "Average Score:";
            // 
            // lblAvgScoreDisplay
            // 
            lblAvgScoreDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblAvgScoreDisplay.AutoSize = true;
            lblAvgScoreDisplay.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic);
            lblAvgScoreDisplay.Location = new Point(450, 348);
            lblAvgScoreDisplay.Name = "lblAvgScoreDisplay";
            lblAvgScoreDisplay.Size = new Size(53, 20);
            lblAvgScoreDisplay.TabIndex = 8;
            lblAvgScoreDisplay.Text = "0000";
            // 
            // frmHighScores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 414);
            Controls.Add(lblAvgScoreDisplay);
            Controls.Add(lblAvgScore);
            Controls.Add(lblAvgTimeDisplay);
            Controls.Add(lblAvgTime);
            Controls.Add(lblHighScores);
            Controls.Add(btnFinish);
            Controls.Add(dgvHighScores);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmHighScores";
            Text = "High Scores";
            Load += FrmHighScores_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHighScores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem sortToolStripMenuItem;
        private DataGridView dgvHighScores;
        private Button btnFinish;
        private Label lblHighScores;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem byNameToolStripMenuItem;
        private ToolStripMenuItem byScoreToolStripMenuItem;
        private ToolStripMenuItem byDateToolStripMenuItem;
        private Label lblAvgTime;
        private Label lblAvgTimeDisplay;
        private Label lblAvgScore;
        private Label lblAvgScoreDisplay;
    }
}