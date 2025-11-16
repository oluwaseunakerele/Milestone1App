using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milestone1App.Data;

namespace Milestone1App.Controllers
{
    [ApiController]
    [Route("api")]
    public class SavedGamesApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SavedGamesApiController(AppDbContext db)
        {
            _db = db;
        }

        // GET localhost/api/showSavedGames
        [HttpGet("showSavedGames")]
        public async Task<IActionResult> ShowSavedGames()
        {
            var games = await _db.Games
                .OrderByDescending(g => g.DateSaved)
                .ToListAsync();

            return Ok(games);
        }

        // GET localhost/api/showSavedGames/5
        [HttpGet("showSavedGames/{id:int}")]
        public async Task<IActionResult> ShowSavedGame(int id)
        {
            var game = await _db.Games.FindAsync(id);
            if (game == null)
                return NotFound();

            return Ok(game);
        }

        // DELETE localhost/api/deleteOneGame/5
        [HttpDelete("deleteOneGame/{id:int}")]
        public async Task<IActionResult> DeleteOneGame(int id)
        {
            var game = await _db.Games.FindAsync(id);
            if (game == null)
                return NotFound();

            _db.Games.Remove(game);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
