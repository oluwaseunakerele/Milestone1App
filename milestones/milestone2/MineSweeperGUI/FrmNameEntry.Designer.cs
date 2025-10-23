namespace MineSweeperGUI
{
    partial class FrmNameEntry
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
            lblName = new Label();
            lblScore = new Label();
            btnOK = new Button();
            txtName = new TextBox();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblName.AutoSize = true;
            lblName.Font = new Font("Tempus Sans ITC", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblName.Location = new Point(12, 9);
            lblName.Name = "lblName";
            lblName.Size = new Size(420, 24);
            lblName.TabIndex = 0;
            lblName.Text = "Congratulations you won. Please enter your name.";
            // 
            // lblScore
            // 
            lblScore.Anchor = AnchorStyles.None;
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(171, 87);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(130, 20);
            lblScore.TabIndex = 1;
            lblScore.Text = "Your score: 0000";
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnOK.Cursor = Cursors.Hand;
            btnOK.Location = new Point(204, 124);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += BtnOK_Click;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Cursor = Cursors.IBeam;
            txtName.Font = new Font("Tempus Sans ITC", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtName.Location = new Point(12, 36);
            txtName.Name = "txtName";
            txtName.Size = new Size(456, 32);
            txtName.TabIndex = 3;
            txtName.TextAlign = HorizontalAlignment.Center;
            // 
            // FrmNameEntry
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 159);
            Controls.Add(txtName);
            Controls.Add(btnOK);
            Controls.Add(lblScore);
            Controls.Add(lblName);
            Name = "FrmNameEntry";
            Text = "Enter Your Name";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblScore;
        private Button btnOK;
        private TextBox txtName;
    }
}