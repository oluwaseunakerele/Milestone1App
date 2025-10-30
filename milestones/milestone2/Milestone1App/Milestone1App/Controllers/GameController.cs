using Microsoft.AspNetCore.Mvc;
using Milestone1App.Filters;
using Milestone1App.Models;
using Milestone1App.Services;

namespace Milestone1App.Controllers
{
    [SessionAuthorize]
    public class GameController : Controller
    {
        private readonly IGameService _gs;

        public GameController(IGameService gs) { _gs = gs; }

        /// <summary>
        /// Displays the StartGame page. Access is restricted by SessionAuthorize: only logged-in users can reach this
        /// page.
        /// </summary>
        /// <returns>StartGame view if logged in, otherwise redirect to Login.</returns>
        public IActionResult StartGame()
        {
            return View(new GameSettings { Rows = 9, Cols = 9, Difficulty = Difficulty.Easy});
        }

        [HttpPost]
        public IActionResult StartGame(GameSettings settings)
        {
            if (settings.Rows < 5 || settings.Cols < 5) { ModelState.AddModelError("", "Pick at least 5x5"); return View(settings); }

            var user = HttpContext.Session.GetString("Username") ?? "Guest";
            var g = _gs.Start(settings, user);

            HttpContext.Session.SetString("GameOwner", g.OwnerUsername);
            HttpContext.Session.SetString("GameId", g.Id.ToString());

            return RedirectToAction("Board", new { id = g.Id });
        }

        public IActionResult Board(int id)
        {
            var g = _gs.Get(id);
            if (g == null) return NotFound();

            var owner = HttpContext.Session.GetString("GameOwner");
            if (owner != g.OwnerUsername) return Forbid();

            if (g.IsOver) return RedirectToAction(g.IsWin ? "Win" : "Loss", new { id });
            return View(g);
        }

        [HttpPost]
        public IActionResult Click(int id, int r, int c)
        {
            var g = _gs.Get(id);

            var owner = HttpContext.Session.GetString("GameOwner");
            if (owner != g.OwnerUsername) return Forbid();

            _gs.Reveal(id, r, c);
            return RedirectToAction("Board", new { id });
        }

        public IActionResult Win(int id)
        {
            var g = _gs.Get(id);
            ViewBag.Score = _gs.ComputeScore(g);
            return View(g);
        }

        public IActionResult Loss(int id)
        {
            return View(_gs.Get(id));
        }
    }
}