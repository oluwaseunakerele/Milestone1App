using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeperClasses
{
    public class Cell
    {
        // Position properties
        public int Row { get; set; }
        public int Column { get; set; }

        // State flags for game logic
        public bool IsVisited { get; set; }
        public bool IsBomb { get; set; }
        public bool IsFlagged { get; set; }
        public int NumOfBombNeighbors { get; set; }
        public bool HasSpecialReward { get; set; }

        /// <summary>
        /// Constructs a cell with mostly default values aside from the position
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        public Cell(int row, int column)
        {
            Row = row;
            Column = column;
            IsVisited = false;
            IsBomb = false;
            IsFlagged = false;
            NumOfBombNeighbors = 0;
            HasSpecialReward = false;
        }

        // Returns a string representation of the cell for debugging
        public override string ToString()
        {
            return
                $"Row: {Row}\n" +
                $"Column: {Column}\n" +
                $"IsBomb: {IsBomb}\n" +
                $"Number of Bombs Nearby: {NumOfBombNeighbors}\n";
        }
    }
}
