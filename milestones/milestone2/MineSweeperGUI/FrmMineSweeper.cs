using MineSweeperClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class FrmMineSweeper : Form
    {
        public bool useBonus = false;
        public Button[,] buttons;
        public Image[] emptyImgs;
        public Image hiddenImg;
        public Board board;
        TimeSpan accumulated;

        public FrmMineSweeper()
        {
            InitializeComponent();
            NewGame();
        }

        /// <summary>
        /// Starts a new game on click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        /// <summary>
        /// Changes a cell's state based on which mouse button was clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCell_MouseDown(object sender, MouseEventArgs e)
        {
            Button btn = (Button)sender;
            Cell cell = (Cell)btn.Tag;
            int row = cell.Row;
            int col = cell.Column;

            if (e.Button == MouseButtons.Left)
            {
                if (cell.HasSpecialReward)
                {
                    MessageBox.Show("You got a power up!");
                    cell.HasSpecialReward = false;
                    board.RemainingRewards++;
                }

                if (useBonus)
                {
                    board.UseSpecialBonus(cell);
                    useBonus = false;
                    btnRewardsDisplay.FlatAppearance.BorderColor = default;
                }
                else
                {
                    board.FloodFill(row, col);
                }

                if (!cell.IsFlagged)
                {
                    board.Score += 100;
                }

                lblScoreDisplay.Text = board.Score.ToString();
            }
            else if (e.Button == MouseButtons.Right)
            {
                cell.IsFlagged = !cell.IsFlagged;
            }

            UpdateButtons();
            CheckGameState();
        }

        /// <summary>
        /// Sets up the reward to be used and updates the display to show player it is active
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UseRewards_Click(object sender, EventArgs e)
        {
            if (!useBonus && board.RemainingRewards > 0)
            {
                btnRewardsDisplay.FlatAppearance.BorderColor = Color.Crimson;
                useBonus = true;
            }
            else
            {
                btnRewardsDisplay.FlatAppearance.BorderColor = default;
                useBonus = false;
            }
        }

        /// <summary>
        /// Saves the State of the game
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveGame_Click(object sender, EventArgs e)
        {
            using SaveFileDialog saveFile = new();
            saveFile.Title = "Save File";
            saveFile.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            saveFile.FilterIndex = 1;
            board.Time.Stop();

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                string fileName = saveFile.FileName;
                try
                {
                    if (fileName.EndsWith(".json"))
                    {
                        board.Elapsed = board.Time.Elapsed;
                        string json = ServiceStack.Text.JsonSerializer.SerializeToString(board);
                        File.WriteAllText(fileName, json);
                    }
                    else
                    {
                        MessageBox.Show("Invalid file extension");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving file: {ex.Message}");
                }
            }
            board.Time.Start();
        }

        /// <summary>
        /// Loads a previously saved game
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoadGame_Click(object sender, EventArgs e)
        {
            pnlBoard.Enabled = true;
            using OpenFileDialog openFile = new();
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string fileName = openFile.FileName;

                    if (fileName.EndsWith(".json"))
                    {
                        string json = File.ReadAllText(fileName);
                        board = ServiceStack.Text.JsonSerializer.DeserializeFromString<Board>(json);
                        accumulated = board.Elapsed;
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
            }
            lblScoreDisplay.Text = board.Score.ToString();

            buttons = new Button[board.Size, board.Size];
            SetupButtons();
            UpdateButtons();

            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += LblTimeDisplay_Update;
            timer.Start();
            board.Time.Restart();
        }

        private void LblTimeDisplay_Update(object s, EventArgs e)
        {
            TimeSpan total = accumulated + board.Time.Elapsed;
            lblStartTimeDisplay.Text = total.ToString(@"hh\:mm\:ss");
        }

        #region Helper Methods ######################################################################################################

        /// <summary>
        /// Sets the variables and uses the input from the player to build and set up the board
        /// </summary>
        private void NewGame()
        {
            hiddenImg = ConvertToImg(Properties.Resources.Tile_Flat);
            emptyImgs = [
                        ConvertToImg(Properties.Resources.Tile_1),
                        ConvertToImg(Properties.Resources.Tile_2)
                        ];

            pnlBoard.Enabled = true;

            this.Hide();
            using (var form = new FrmSettings())
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int size = form.BoardSize;
                    int diff = form.Difficulty;

                    board = new(size, diff);
                    buttons = new Button[size, size];
                }
                if (result == DialogResult.Yes)
                {
                    board = form.Board;
                    accumulated = board.Elapsed;
                    buttons = new Button[board.Size, board.Size];
                }
            }

            if (board == null)
            {
                MessageBox.Show("Critical error: board is missing");
                Environment.Exit(0);
            }

            lblStartTimeDisplay.Text = board.Time.Elapsed.ToString(@"hh\:mm\:ss");
            lblScoreDisplay.Text = board.Score.ToString();

            SetupButtons();
            UpdateButtons();

            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += LblTimeDisplay_Update;
            timer.Start();

            board.Time.Restart();
            
            this.Show();
        }

        /// <summary>
        /// Creates each button and adds the mouse down event handler
        /// </summary>
        private void SetupButtons()
        {
            Random random = new();
            pnlBoard.Controls.Clear();

            int btnSize = pnlBoard.Width / board.Size;

            for (int row = 0; row < board.Size; row++)
            {
                for (int col = 0; col < board.Size; col++)
                {
                    buttons[row, col] = new()
                    {
                        Width = btnSize,
                        Height = btnSize,

                        Left = row * btnSize,
                        Top = col * btnSize
                    };

                    buttons[row, col].MouseDown += BtnCell_MouseDown;
                    buttons[row, col].Tag = board.Cells[row, col];

                    buttons[row, col].BackgroundImage = random.Next(2) == 1 ? emptyImgs[0] : emptyImgs[1];
                    buttons[row, col].BackgroundImageLayout = ImageLayout.Stretch;

                    pnlBoard.Controls.Add(buttons[row, col]);
                }
            }
        }

        /// <summary>
        /// loops through the board and updates each button's image to correspond with its state
        /// </summary>
        private void UpdateButtons()
        {
            foreach (Button b in buttons)
            {
                Cell cell = (Cell)b.Tag;


                Image[] numImgs = [
                    ConvertToImg(Properties.Resources.Number_1),
                        ConvertToImg(Properties.Resources.Number_2),
                        ConvertToImg(Properties.Resources.Number_3),
                        ConvertToImg(Properties.Resources.Number_4),
                        ConvertToImg(Properties.Resources.Number_5),
                        ConvertToImg(Properties.Resources.Number_6),
                        ConvertToImg(Properties.Resources.Number_7),
                        ConvertToImg(Properties.Resources.Number_8),
                    ];

                if (!cell.IsVisited && !cell.IsFlagged && (b.BackgroundImage != emptyImgs[0] && b.BackgroundImage != emptyImgs[1]))
                {
                    Random random = new();
                    b.BackgroundImage = random.Next(2) == 1 ? emptyImgs[0] : emptyImgs[1];
                }
                else if (cell.IsVisited && !cell.IsFlagged)
                {

                    Image resource;

                    int neighbors = cell.NumOfBombNeighbors;
                    if (neighbors != 0 && neighbors != 9)
                    {
                        resource = numImgs[neighbors - 1];
                    }
                    else if (neighbors == 0)
                    {
                        resource = ConvertToImg(Properties.Resources.Tile_Flat);
                    }
                    else
                    {
                        resource = b.BackgroundImage;
                    }

                    b.BackgroundImage = resource;
                }

                if (cell.IsFlagged)
                {
                    b.BackgroundImage = ConvertToImg(Properties.Resources.Gold);
                }
                else if (cell.IsBomb && cell.IsVisited)
                {
                    b.BackgroundImage = ConvertToImg(Properties.Resources.Skull);
                }
            }

            btnRewardsDisplay.Text = board.RemainingRewards.ToString();
        }

        /// <summary>
        /// Checks the game state popping up a message and locking the board on a loss, allowing the player to enter their name for the highscore list on a win, or continuing if still in progress
        /// </summary>
        private void CheckGameState()
        {
            Board.GameState state = board.DetermineGameState();

            switch (state)
            {
                case Board.GameState.Lost:
                    MessageBox.Show("Looks like you lost :(\r\nBetter luck next time!");
                    pnlBoard.Enabled = false;
                    break;

                case Board.GameState.Won:
                    pnlBoard.Enabled = false;
                    string playerName = "";
                    board.Score = (int)board.DetermineFinalScore();

                    using (FrmNameEntry frmNameEntry = new(board.Score))
                    {
                        if (frmNameEntry.ShowDialog() == DialogResult.OK)
                        {
                            playerName = frmNameEntry.Input;
                        }
                    }

                    frmHighScores frmHighScores = new(playerName, board.Score, board.Time.Elapsed);
                    frmHighScores.ShowDialog();
                    break;

                case Board.GameState.InProgress:
                    break;
            }
        }

        /// <summary>
        /// Converts the passed resource byte array into an image that is then returned.
        /// </summary>
        /// <param name="raw"></param>
        /// <returns></returns>
        private Image ConvertToImg(byte[] raw)
        {
            Image img;
            using (var ms = new MemoryStream(raw))
            {
                // This will throw if raw[] is not valid image data
                using var tmp = Image.FromStream(ms);

                // Clone into a Bitmap so we can safely dispose the stream & tmp
                img = new Bitmap(tmp);
            }

            return img;
        }

        #endregion
    }
}
