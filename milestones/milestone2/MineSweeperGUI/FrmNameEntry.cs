using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class FrmNameEntry : Form
    {
        public int Score;
        public string Input = "";

        public FrmNameEntry(int score)
        {
            InitializeComponent();
            this.Score = score;
            lblScore.Text = $"Your score: {Score:0000}";
        }

        /// <summary>
        /// Sets the dialog result to ok and assigns the input property to the input text if it exists, else it warns the player with a pop up
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() != "")
            {
                Input = txtName.Text;
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Please enter a name.");
            }
        }
    }
}
