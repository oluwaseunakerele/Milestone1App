namespace Milestone1App.Models
{
    /// <summary>
    /// Represents a single cell in a game board
    /// </summary>
    public class Cell
    {
        /// <summary>
        /// Whether or not cell is a mine
        /// </summary>
        public bool IsMine { get; set; }

        /// <summary>
        /// Whether or not cell has been revealed
        /// </summary>
        public bool IsRevealed { get; set; }

        /// <summary>
        /// The number of neighbors of the cell
        /// </summary>
        public int NeighborNumber { get; set; }
    }
}
