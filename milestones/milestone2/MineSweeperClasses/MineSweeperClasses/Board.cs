using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeperClasses
{
    public class Board
    {
        // Board properties
        public int Score { get; set; }
        public int Size { get; set; }
        public Stopwatch Time { get; set; }
        public TimeSpan Elapsed { get; set; }
        public int Difficulty { get; set; }
        public double BombFillPercentage { get; set; }
        public int RemainingRewards { get; set; }
        [IgnoreDataMember]
        public Cell[,] Cells { get; set; }
        [DataMember(Name = "Cells")]
        public Cell[][] CellsProxy
        {
            get
            {
                if (Cells == null) return null;
                var rows = Cells.GetLength(0);
                var cols = Cells.GetLength(1);
                var jagged = new Cell[rows][];
                for (var r = 0; r < rows; r++)
                {
                    jagged[r] = new Cell[cols];
                    for (var c = 0; c < cols; c++)
                        jagged[r][c] = Cells[r, c];
                }
                return jagged;
            }
            set
            {
                if (value == null)
                {
                    Cells = null;
                    return;
                }
                var rows = value.Length;
                var cols = value[0].Length;
                Cells = new Cell[rows, cols];
                for (var r = 0; r < rows; r++)
                    for (var c = 0; c < cols; c++)
                        Cells[r, c] = value[r][c];
            }
        }

        // Enumeration to represent game state.
        public enum GameState
        {
            Lost,
            Won,
            InProgress
        }

        /// <summary>
        /// Constructs the board and initializes and sets up the cells
        /// </summary>
        /// <param name="size"></param>
        /// <param name="difficulty"></param>
        public Board(int size, int difficulty)
        {
            Score = 0;
            Size = size;
            Difficulty = difficulty;
            Cells = new Cell[size, size];
            Time = new();
            Time.Start();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Cells[i, j] = new Cell(i, j);
                }
            }

            InitializeBoard();
        }

        /// <summary>
        /// Sets up the bombs based on difficulty
        /// </summary>
        public void SetupBombs()
        {
            Random random = new();

            // set bomb fill percentage according to the difficulty level
            BombFillPercentage = Difficulty switch
            {
                1 => 0.1,
                2 => 0.2,
                3 => 0.3,
                4 => 0.4,
                5 => 0.5,
                _ => 1,
            };

            // randomly assign bombs to cells
            foreach (Cell c in Cells)
            {
                c.IsBomb = (random.NextDouble() + BombFillPercentage) >= 1;
            }
        }

        /// <summary>
        /// count the number of bombs in neighboring cells
        /// </summary>
        public void CountNearbyBombs()
        {
            foreach (Cell c in Cells)
            {
                if (c.IsBomb)
                {
                    c.NumOfBombNeighbors = 9;
                    continue;
                }

                c.NumOfBombNeighbors = CheckNeighbors(c.Row, c.Column);
            }
        }

        /// <summary>
        /// Sets up the rewards in the board randomly
        /// </summary>
        public void SetupRewards()
        {
            Random random = new();
            foreach (Cell c in Cells)
            {
                if (!c.IsBomb)
                {
                    c.HasSpecialReward = (random.NextDouble() + 0.1) >= 1;
                }
            }
        }

        /// <summary>
        /// Uses the reward which gives the player a risk free next move
        /// </summary>
        /// <param name="targetCell"></param>
        public void UseSpecialBonus(Cell targetCell)
        {
            if (targetCell.IsBomb)
            {
                targetCell.IsFlagged = true;
                targetCell.IsVisited = false;
                Console.WriteLine("Ka-ZZZT! Looks like you were able to block the explosion");
            }
            else
            {
                targetCell.IsVisited = true;
                Console.WriteLine("Doesn't appear to be a mine here");
            }

            RemainingRewards--;
        }

        /// <summary>
        /// Determines the gamestate. called after each move and returns an enum of won, lost, or inprogress
        /// </summary>
        /// <returns></returns>
        public GameState DetermineGameState()
        {
            bool stillPlaying = false;
            foreach (Cell c in Cells)
            {
                if (c.IsVisited && c.IsBomb)
                {
                    return GameState.Lost;
                }

                if (!c.IsVisited && !c.IsBomb)
                {
                    stillPlaying = true;
                }
            }

            if (stillPlaying)
            {
                return GameState.InProgress;
            }
            return GameState.Won;
        }

        /// <summary>
        /// Sets the cells of all neighboring empty cells to visited recursively
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        public void FloodFill(int row, int col)
        {
            bool end = false;
            if (row < 0 || row >= Size || col < 0 || col >= Size)
            {
                return;
            }

            if (Cells[row, col].NumOfBombNeighbors != 0)
            {
                end = true;
            }

            if (Cells[row, col].HasSpecialReward)
            {
                Cells[row, col].HasSpecialReward = false;
            }

            if (Cells[row, col].IsVisited || Cells[row, col].IsFlagged)
            {
                return;
            }

            Cells[row, col].IsVisited = true;
            Score += 100;

            if (!end)
            {
                FloodFill(row - 1, col);
                FloodFill(row, col + 1);
                FloodFill(row + 1, col);
                FloodFill(row, col - 1);
            }

            return;
        }

        public decimal DetermineFinalScore()
        {
            
            decimal secs = Math.Max((decimal)Time.Elapsed.TotalSeconds + (decimal)Elapsed.TotalSeconds, 1m);
            decimal bonus = RemainingRewards + 1;
            return bonus * 5000m / (secs / 10);
        }

        #region Helper Methods

        /// <summary>
        /// Initializes the board by setting up bombs and counting nearby bombs
        /// </summary>
        private void InitializeBoard()
        {
            SetupBombs();
            SetupRewards();
            CountNearbyBombs();
        }

        /// <summary>
        /// Checks all neighbors of the passed cell for bombs and returns the total number
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        private int CheckNeighbors(int row, int column)
        {
            int neighbors = 0;

            // allows for setting boundaries of neighboring cells without risking an IndexOutOfBounds exception
            int rowStart = Math.Max(0, row - 1);
            int rowEnd = Math.Min(Size - 1, row + 1);
            int colStart = Math.Max(0, column - 1);
            int colEnd = Math.Min(Size - 1, column + 1);

            // loops through neighboring cells
            for (int i = rowStart; i <= rowEnd; i++)
            {
                for (int j = colStart; j <= colEnd; j++)
                {
                    if (Cells[i, j].IsBomb)
                    {
                        neighbors++;
                    }
                }
            }

            return neighbors;
        }

        /// <summary>
        /// Returns a string representation for debugging purposes
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string returnStr = "";
            foreach (Cell c in Cells)
            {
                returnStr += c.ToString();
            }

            return returnStr;
        }

        #endregion
    }
}
