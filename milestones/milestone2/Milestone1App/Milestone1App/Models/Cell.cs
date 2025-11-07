namespace Milestone1App.Models
{
    /// <summary>
    /// Represents a single cell in a game board
    /// </summary>
    public class Cell
    {
        /// <summary>
        /// Row position of the cell in the board
        /// </summary>
        public int Row { get; set; }

        /// <summary>
        /// Column position of the cell in the board
        /// </summary>
        public int Col { get; set; }

        /// <summary>
        /// Whether or not cell is a mine
        /// </summary>
        public bool IsMine { get; set; }

        /// <summary>
        /// Whether or not cell has been revealed
        /// </summary>
        public bool IsRevealed { get; set; }

        /// <summary>
        /// Whether or not cell has been flagged by the player (right-click)
        /// </summary>
        public bool IsFlagged { get; set; }

        /// <summary>
        /// The number of neighbors of the cell
        /// </summary>
        public int NeighborNumber { get; set; }


    }
}
