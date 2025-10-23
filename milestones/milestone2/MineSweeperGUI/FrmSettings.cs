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
    public partial class FrmSettings : Form
    {
        public int BoardSize { get; set; }
        public int Difficulty { get; set; }
        public Board Board { get; set; }

        public FrmSettings()
        {
            InitializeComponent();
        }

        private void TrkSize_ValChange(object sender, EventArgs e)
        {
            lblSizeDisplay.Text = trkSize.Value.ToString();
        }

        private void TrkDifficulty_ValChange(object sender, EventArgs e)
        {
            lblDifficultyDisplay.Text = trkDifficulty.Value.ToString();
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            BoardSize = trkSize.Value;
            Difficulty = trkDifficulty.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFile = new();
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string fileName = openFile.FileName;

                    if (fileName.EndsWith(".json"))
                    {
                        string json = File.ReadAllText(fileName);
                        Board = ServiceStack.Text.JsonSerializer.DeserializeFromString<Board>(json);
                    }
                    else
                    {
                        MessageBox.Show($"Invalid file extension");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading file: {ex.Message}");
                }
                DialogResult = DialogResult.Yes;
                Close();
            }
        }
    }
}
