using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Milestone1App.Data;
using Milestone1App.Models;
using Newtonsoft.Json;

namespace Milestone1App.Services
{
    public interface IGameService
    {
        // Starts a new game using the provided settings and records the owner
        GameState Start(GameSettings settings, string owner);

        // Gets an existing game by id, or null if not found
        GameState? Get(int id);

        // Reveals a cell at row r, col c and returns the list of updated cells
        List<Cell> Reveal(int id, int r, int c);

        // Toggles a flag on a cell and returns the updated cell or null if invalid
        Cell? ToggleFlag(int id, int r, int c);

        // Computes a score based on time, board size, and difficulty
        int ComputeScore(GameState g);

        // Reveals all mines for game over display
        void RevealAllMines(int id);

        // Saves the current game to the database and returns the new record id
        Task<int> SaveGameAsync(int userId, GameState state);

        // Extra methods for saved games list and loading or deleting
        Task<List<GameRecord>> GetSavedGamesAsync(int userId);
        Task<GameState?> LoadSavedGameAsync(int recordId, int userId);
        Task DeleteSavedGameAsync(int recordId, int userId);
    }

    public class GameService : IGameService
    {
        // Store of games by integer id, shared across requests
        private static readonly Dictionary<int, GameState> _games = new Dictionary<int, GameState>();
        private static int _nextId = 1;

        // Database context for saving and loading game records
        private readonly AppDbContext _db;

        public GameService(AppDbContext db)
        {
            _db = db;
        }

        public GameState Start(GameSettings settings, string owner)
        {
            var g = new GameState
            {
                Id = _nextId++,
                OwnerUsername = owner,
                Rows = settings.Rows,
                Cols = settings.Cols,
                Difficulty = settings.Difficulty,
                Board = new Cell[settings.Rows, settings.Cols],
                StartTime = DateTime.UtcNow
            };

            // Allocate each Cell in the grid
            for (int r = 0; r < settings.Rows; r++)
            {
                for (int c = 0; c < settings.Cols; c++)
                {
                    g.Board[r, c] = new Cell
                    {
                        Row = r,
                        Col = c,
                        IsMine = false,
                        IsRevealed = false,
                        IsFlagged = false,
                        NeighborNumber = 0
                    };
                }
            }

            // Decide mine count
            int mines = settings.Difficulty switch
            {
                Difficulty.Easy => (int)(0.10 * settings.Rows * settings.Cols),
                Difficulty.Normal => (int)(0.15 * settings.Rows * settings.Cols),
                _ => (int)(0.20 * settings.Rows * settings.Cols)
            };
            g.MineCount = mines;

            // Place mines at random locations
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

            // Precompute neighbor counts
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
                            if (dr == 0 && dc == 0) continue;

                            int rr = r + dr;
                            int cc = c + dc;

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

            _games[g.Id] = g;
            return g;
        }

        public GameState? Get(int id) =>
            _games.TryGetValue(id, out var g) ? g : null;

        public List<Cell> Reveal(int id, int r, int c)
        {
            var affectedCells = new List<Cell>();
            var g = Get(id);
            if (g == null || g.IsOver)
                return affectedCells;

            var cell = g.Board[r, c];

            // Nothing to do for revealed or flagged cells
            if (cell.IsRevealed || cell.IsFlagged)
                return affectedCells;

            cell.IsFlagged = false;
            cell.IsRevealed = true;
            affectedCells.Add(cell);

            // Hit a mine
            if (cell.IsMine)
            {
                g.IsOver = true;
                g.IsWin = false;
                return affectedCells;
            }

            g.RevealedCount++;

            // Flood reveal if zero neighbors
            if (cell.NeighborNumber == 0)
            {
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;

                        int rr = r + dr;
                        int cc = c + dc;

                        if (rr >= 0 && cc >= 0 && rr < g.Rows && cc < g.Cols)
                        {
                            var n = g.Board[rr, cc];
                            if (!n.IsRevealed && !n.IsMine && !n.IsFlagged)
                            {
                                var nestedCells = Reveal(id, rr, cc);
                                affectedCells.AddRange(nestedCells);
                            }
                        }
                    }
                }
            }

            // Check win condition
            int totalSafe = g.Rows * g.Cols - g.MineCount;
            if (g.RevealedCount >= totalSafe)
            {
                g.IsOver = true;
                g.IsWin = true;
            }

            return affectedCells;
        }

        public Cell? ToggleFlag(int id, int r, int c)
        {
            var g = Get(id);
            if (g == null || g.IsOver)
                return null;

            var cell = g.Board[r, c];

            if (!cell.IsRevealed)
            {
                cell.IsFlagged = !cell.IsFlagged;
            }

            return cell;
        }

        public void RevealAllMines(int id)
        {
            var g = Get(id);
            if (g == null) return;

            for (int r = 0; r < g.Rows; r++)
            {
                for (int c = 0; c < g.Cols; c++)
                {
                    if (g.Board[r, c].IsMine)
                    {
                        g.Board[r, c].IsRevealed = true;
                    }
                }
            }
        }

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

            return (int)Math.Round((size * diff * 100) / sec);
        }

        public async Task<int> SaveGameAsync(int userId, GameState state)
        {
            // Newtonsoft can handle the Cell[,] board
            var json = JsonConvert.SerializeObject(state);

            var record = new GameRecord
            {
                UserId = userId,
                DateSaved = DateTime.UtcNow,
                GameData = json
            };

            _db.Games.Add(record);
            await _db.SaveChangesAsync();
            return record.Id;
        }

        public async Task<List<GameRecord>> GetSavedGamesAsync(int userId)
        {
            return await _db.Games
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.DateSaved)
                .ToListAsync();
        }

        public async Task<GameState?> LoadSavedGameAsync(int recordId, int userId)
        {
            var record = await _db.Games
                .FirstOrDefaultAsync(g => g.Id == recordId && g.UserId == userId);

            if (record == null)
                return null;

            var state = JsonConvert.DeserializeObject<GameState>(record.GameData);
            if (state == null)
                return null;

            // Put it back into the in memory store
            _games[state.Id] = state;
            if (state.Id >= _nextId)
                _nextId = state.Id + 1;

            return state;
        }

        public async Task DeleteSavedGameAsync(int recordId, int userId)
        {
            var record = await _db.Games
                .FirstOrDefaultAsync(g => g.Id == recordId && g.UserId == userId);

            if (record == null)
                return;

            _db.Games.Remove(record);
            await _db.SaveChangesAsync();
        }
    }
}
