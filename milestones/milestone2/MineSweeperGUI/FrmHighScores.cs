using MineSweeperClasses;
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
    public partial class frmHighScores : Form
    {
        private static List<GameStat> statList = [];
        private BindingSource bs = [];

        /// <summary>
        /// Constructs the form and adds the gamestat to the current list
        /// </summary>
        /// <param name="name"></param>
        /// <param name="score"></param>
        public frmHighScores(string name, int score, TimeSpan time)
        {
            InitializeComponent();

            

            bs.DataSource = statList;
            dgvHighScores.DataSource = bs;

            statList.Add(new GameStat(
                statList.Count + 1,
                name,
                score,
                time
                ));

            dgvHighScores.Columns[3].DefaultCellStyle.Format = @"hh\:mm\:ss";

            bs.ResetBindings(false);
        }

        /// <summary>
        /// Sets the average time and score displays
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmHighScores_Load(object sender, EventArgs e)
        {
            TimeSpan avgTime = TimeSpan.Zero;
            int avgScore = 0;
            
            foreach(DataGridViewRow r in dgvHighScores.Rows)
            {
                avgTime = avgTime.Add((TimeSpan) r.Cells[3].Value);
                avgScore += (int) r.Cells[2].Value;
            }

            lblAvgTimeDisplay.Text = (avgTime / dgvHighScores.RowCount).ToString(@"hh\:mm\:ss");
            lblAvgScoreDisplay.Text = (avgScore / dgvHighScores.RowCount).ToString();
        }

        /// <summary>
        /// Sorts the list based on the sub-item clicked and then updates the display
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SortSubItem_Clicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Text)
            {
                case "By Name":
                    statList.Sort((a, b) => a.Name.CompareTo(b.Name));
                    break;

                case "By Score":
                    statList.Sort((a, b) => b.Score.CompareTo(a.Score));
                    break;

                case "By Date":
                    statList.Sort((a, b) => b.Time.CompareTo(a.Time));
                    break;

                default:
                    break;
            }
            bs.ResetBindings(false);
        }

        private void BtnFinish_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
