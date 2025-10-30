using Milestone1App.Models;

namespace Milestone1App.Services
{
    public interface IGameService
    {
        /// Starts a new game using the provided settings and records the owner.
        GameState Start(GameSettings settings, string owner);

        /// Gets an existing game by id. Returns null if not found.
        GameState? Get(int id);

        /// Reveals a cell at row r, col c, updating game state and win/lose as needed.
        void Reveal(int id, int r, int c);

        /// Computes a score based on time, board size, and difficulty.
        int ComputeScore(GameState g);
    }

    public class GameService : IGameService
    {
        // In-memory store of games by integer id.
        // If this is a singleton and can be hit by multiple requests at once,
        // consider ConcurrentDictionary for thread safety.
        private readonly Dictionary<int, GameState> _games = [];

        // Simple auto-increment id for new games.
        private int _nextId = 1;

        public GameState Start(GameSettings settings, string owner)
        {
            // Create and initialize a new game.
            GameState g = new()
            {
                Id = _nextId++,
                OwnerUsername = owner,
                Rows = settings.Rows,
                Cols = settings.Cols,
                Difficulty = settings.Difficulty,
                Board = new Cell[settings.Rows, settings.Cols],
                // Ensure your GameState has StartTime or StartedUtc set here
                StartTime = DateTime.UtcNow
            };

            // Allocate each Cell instance in the 2D array.
            for (int r = 0; r < settings.Rows; r++)
            {
                for (int c = 0; c < settings.Cols; c++)
                {
                    g.Board[r, c] = new Cell();
                }
            }

            // Choose mine count based on difficulty and board area.
            int mines = settings.Difficulty switch
            {
                Difficulty.Easy => (int)(0.10 * settings.Rows * settings.Cols),
                Difficulty.Normal => (int)(0.15 * settings.Rows * settings.Cols),
                _ => (int)(0.20 * settings.Rows * settings.Cols),
            };
            g.MineCount = mines;

            // Place mines at random empty cells.
            var rand = new Random();
            int placed = 0;
            while (placed < mines)
            {
                int r = rand.Next(settings.Rows);
                int c = rand.Next(settings.Cols);
                if (!g.Board[r, c].IsMine)
                {
                    g.Board[r, c].IsMine = true;
                    placed++;
                }
            }

            // Precompute neighbor counts for all non-mine cells.
            for (int r = 0; r < g.Rows; r++)
            {
                for (int c = 0; c < g.Cols; c++)
                {
                    if (g.Board[r, c].IsMine) continue;

                    int count = 0;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            // Optional optimization: skip the center cell
                            if (dr == 0 && dc == 0) continue;

                            int rr = r + dr;
                            int cc = c + dc;

                            // Bounds check before indexing
                            if (rr >= 0 && cc >= 0 && rr < g.Rows && cc < g.Cols)
                            {
                                if (g.Board[rr, cc].IsMine)
                                    count++;
                            }
                        }
                    }
                    g.Board[r, c].NeighborNumber = count;
                }
            }

            // Save new game to the in-memory store.
            _games[g.Id] = g;
            return g;
        }

        // Try-get pattern for the in-memory store.
        public GameState? Get(int id) => _games.TryGetValue(id, out var g) ? g : null;

        /// <summary>
        /// Ran on each cell click to reveal, check if win or loss occurs.
        /// Uses recursive flood fill to reveal all applicable cells.
        /// </summary>
        /// <param name="id">Id of the game being updated.</param>
        /// <param name="r">Row of the cell that was clicked.</param>
        /// <param name="c">Column of the cell that was clicked.</param>
        public void Reveal(int id, int r, int c)
        {
            var g = Get(id);
            if (g == null || g.IsOver) return;

            var cell = g.Board[r, c];

            // No work if already revealed
            if (cell.IsRevealed) return;

            // Reveal current cell
            cell.IsRevealed = true;

            // If it is a mine, instant loss
            if (cell.IsMine)
            {
                g.IsOver = true;
                g.IsWin = false;
                return;
            }

            // Count a safe reveal
            g.RevealedCount++;

            // If zero neighbors, flood-reveal neighbors.
            if (cell.NeighborNumber == 0)
            {
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue; // skip center

                        int rr = r + dr;
                        int cc = c + dc;

                        if (rr >= 0 && cc >= 0 && rr < g.Rows && cc < g.Cols)
                        {
                            var n = g.Board[rr, cc];
                            if (!n.IsRevealed && !n.IsMine)
                            {
                                Reveal(id, rr, cc);
                            }
                        }
                    }
                }
            }

            // Win condition: all non-mine cells revealed
            int totalSafe = g.Rows * g.Cols - g.MineCount;
            if (g.RevealedCount >= totalSafe)
            {
                g.IsOver = true;
                g.IsWin = true;
            }
        }

        /// <summary>
        /// Computes the score on game end
        /// </summary>
        /// <param name="g">Game state</param>
        /// <returns></returns>
        public int ComputeScore(GameState g)
        {
            double sec = Math.Max(1, (DateTime.UtcNow - g.StartTime).TotalSeconds);
            double size = g.Rows * g.Cols;
            double diff = g.Difficulty switch
            {
                Difficulty.Easy => 1.0,
                Difficulty.Normal => 1.5,
                Difficulty.Hard => 2.0,
                _ => 1.0
            };

            // Simple score formula
            return (int)Math.Round((size * diff * 100) / sec);
        }
    }
}
