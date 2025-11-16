using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Milestone1App.Filters;
using Milestone1App.Models;
using Milestone1App.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milestone1App.Controllers
{
    [SessionAuthorize]
    public class GameController : Controller
    {
        private readonly IGameService _gs;

        public GameController(IGameService gs)
        {
            _gs = gs;
        }

        public IActionResult StartGame() =>
            View(new GameSettings { Rows = 9, Cols = 9, Difficulty = Difficulty.Easy });

        [HttpPost]
        public IActionResult StartGame(GameSettings settings)
        {
            if (settings.Rows < 5 || settings.Cols < 5)
            {
                ModelState.AddModelError("", "Pick at least 5x5");
                return View(settings);
            }

            var user = HttpContext.Session.GetString("Username") ?? "Guest";
            var g = _gs.Start(settings, user);

            HttpContext.Session.SetString("GameOwner", g.OwnerUsername);
            HttpContext.Session.SetString("GameId", g.Id.ToString());
            HttpContext.Session.SetString("PageLoadTime",
                DateTime.Now.ToString("M/d/yyyy h:mm:ss tt"));

            return RedirectToAction("Board", new { id = g.Id });
        }

        public IActionResult Board(int id)
        {
            var g = _gs.Get(id);
            if (g == null) return NotFound();

            if (HttpContext.Session.GetString("GameOwner") != g.OwnerUsername)
                return Forbid();

            if (g.IsOver)
                return RedirectToAction(g.IsWin ? "Win" : "Loss", new { id });

            ViewBag.PageLoadTime = HttpContext.Session.GetString("PageLoadTime");

            // keep the current game id in session so SaveGame can find it
            HttpContext.Session.SetString("GameId", id.ToString());

            return View(g);
        }

        [HttpPost]
        public IActionResult CellClick(int id, int r, int c)
        {
            var g = _gs.Get(id);
            if (g == null || HttpContext.Session.GetString("GameOwner") != g.OwnerUsername)
                return Json(new { success = false, message = "Invalid access" });

            List<Cell> affected = _gs.Reveal(id, r, c);
            g = _gs.Get(id);

            ViewBag.GameOver = g.IsOver;
            ViewBag.IsWin = g.IsWin;
            ViewBag.GameId = id;

            return PartialView("_CellUpdates", affected);
        }

        [HttpPost]
        public IActionResult ToggleFlag(int id, int r, int c)
        {
            var g = _gs.Get(id);
            if (g == null || HttpContext.Session.GetString("GameOwner") != g.OwnerUsername)
                return Json(new { success = false, message = "Invalid access" });

            Cell? cell = _gs.ToggleFlag(id, r, c);
            if (cell == null)
                return Json(new { success = false, message = "Invalid cell" });

            ViewBag.GameId = id;
            return PartialView("_SingleCell", cell);
        }

        [HttpGet]
        public IActionResult CheckStatus(int id)
        {
            var g = _gs.Get(id);
            if (g == null || !g.IsOver)
                return Json(new { gameOver = false });

            var redirectUrl = Url.Action(g.IsWin ? "Win" : "Loss", new { id });
            return Json(new { gameOver = true, redirectUrl });
        }

        public IActionResult Win(int id)
        {
            var g = _gs.Get(id);
            ViewBag.Score = _gs.ComputeScore(g);
            return View(g);
        }

        public IActionResult Loss(int id) => View(_gs.Get(id));

        // save the current game
        [HttpPost]
        public async Task<IActionResult> SaveGame()
        {
            var gameIdText = HttpContext.Session.GetString("GameId");
            if (string.IsNullOrEmpty(gameIdText) || !int.TryParse(gameIdText, out int gameId))
            {
                TempData["SaveMessage"] = "No active game to save.";
                return RedirectToAction("StartGame");
            }

            var game = _gs.Get(gameId);
            if (game == null)
            {
                TempData["SaveMessage"] = "Game not found.";
                return RedirectToAction("StartGame");
            }

            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            int savedId = await _gs.SaveGameAsync(userId, game);
            TempData["SaveMessage"] = $"Game saved. Record id {savedId}.";

            return RedirectToAction("Board", new { id = gameId });
        }

        // show list of saved games
        [HttpGet]
        public async Task<IActionResult> SavedGames()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var games = await _gs.GetSavedGamesAsync(userId);
            return View(games);          // looks for Views/Game/SavedGames.cshtml
        }

        // load one saved game and return to Board
        [HttpGet]
        public async Task<IActionResult> LoadSavedGame(int recordId)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var state = await _gs.LoadSavedGameAsync(recordId, userId);

            if (state == null)
            {
                TempData["SaveMessage"] = "Saved game not found.";
                return RedirectToAction("SavedGames");
            }

            HttpContext.Session.SetString("GameOwner", state.OwnerUsername);
            HttpContext.Session.SetString("GameId", state.Id.ToString());
            HttpContext.Session.SetString("PageLoadTime",
                DateTime.Now.ToString("M/d/yyyy h:mm:ss tt"));

            return RedirectToAction("Board", new { id = state.Id });
        }

        // delete a saved game and return to list
        [HttpPost]
        public async Task<IActionResult> DeleteSavedGame(int recordId)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            await _gs.DeleteSavedGameAsync(recordId, userId);
            return RedirectToAction("SavedGames");
        }
    }
}
