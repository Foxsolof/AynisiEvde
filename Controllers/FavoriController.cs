using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AynısıEvde.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class FavoriController : ControllerBase
    {
        private readonly testdatabase _db;
        public FavoriController(testdatabase db) => _db = db;



        // Giriş yapınca sahip olduklarımı almak için.
        [HttpGet]
        public async Task<IActionResult> GetFavors()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var liste = await (
                from e in _db.favoriler
                join m in _db.recipes_table on e.recipe_id equals m.recipe_id
                where e.user_id == userId
                select new
                {
                    recipe_id = e.recipe_id,
                    recipe_name = m.recipe_name,
                    recipe_video = m.recipe_video
                }
            ).ToListAsync();

            return Ok(liste);
        }

        public class FavoriRequest
        {
            public int recipe_id { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> Guncelle([FromBody] FavoriRequest req)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var mevcut = await _db.favoriler
                .FirstOrDefaultAsync(e => e.user_id == userId && e.recipe_id == req.recipe_id);

            if (mevcut != null)
            {

                _db.favoriler.Remove(mevcut);
                await _db.SaveChangesAsync();
                return Ok(new { isFavorited = false, message = "Favorilerden çıkarıldı." });
            }
            else
            {

                _db.favoriler.Add(new favourites_list
                {
                    user_id = userId,
                    recipe_id = req.recipe_id
                });
                await _db.SaveChangesAsync();
                return Ok(new { isFavorited = true, message = "Favorilere eklendi." });
            }

            //// Hesaptan malzeme silme
            //[HttpDelete("{ingredientId}")]
            //public async Task<IActionResult> Sil(int ingredientId)
            //{
            //    var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //    if (!int.TryParse(userIdStr, out int userId))
            //        return Unauthorized();

            //    var kayit = await _db.kullaniciMalzemeleri
            //        .FirstOrDefaultAsync(e => e.user_id == userId && e.ingredient_id == ingredientId);

            //    if (kayit == null)
            //        return NotFound();

            //    _db.kullaniciMalzemeleri.Remove(kayit);
            //    await _db.SaveChangesAsync();
            //    return Ok(new { message = "Malzeme silindi." });
            //}
        }
    }
}