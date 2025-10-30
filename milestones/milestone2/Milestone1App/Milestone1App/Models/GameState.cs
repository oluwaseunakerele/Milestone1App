namespace Milestone1App.Models
{
    /// <summary>
    /// Enumeration for the 3 levels
    /// </summary>
    public enum Difficulty { Easy, Normal, Hard }

    /// <summary>
    /// Represents everything to do with a game
    /// </summary>
    public class GameState
    {
        /// <summary>
        /// Id for a given game state
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Username of the user who started the game
        /// </summary>
        public string OwnerUsername { get; set; }

        /// <summary>
        /// Number of rows in the board
        /// </summary>
        public int Rows { get; set; }

        /// <summary>
        /// Number of columns in the board
        /// </summary>
        public int Cols { get; set; }

        /// <summary>
        /// Difficulty that was selected
        /// </summary>
        public Difficulty Difficulty { get; set; }

        /// <summary>
        /// Time that the game started
        /// </summary>
        public DateTime StartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// Whether the game is finished
        /// </summary>
        public bool IsOver {  get; set; }

        /// <summary>
        /// Whether the game was won
        /// </summary>
        public bool IsWin {  get; set; }

        /// <summary>
        /// A 2d representation of all cells in the game board
        /// </summary>
        public Cell[,] Board { get; set; }

        /// <summary>
        /// The number of cells revealed
        /// </summary>
        public int RevealedCount { get; set; }

        /// <summary>
        /// The number of mines in the board
        /// </summary>
        public int MineCount { get; set; }
    }
}
