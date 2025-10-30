namespace Milestone1App.Models
{
    /// <summary>
    /// Starting settings for a new game including board size and difficulty
    /// </summary>
    public class GameSettings
    {
        /// <summary>
        /// Number of rows
        /// </summary>
        public int Rows { get; set; }

        /// <summary>
        /// Number of cols
        /// </summary>
        public int Cols { get; set; }

        /// <summary>
        /// Difficulty level
        /// </summary>
        public Difficulty Difficulty { get; set; }
    }
}
