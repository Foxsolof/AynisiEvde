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
    public class HomeIngController : ControllerBase
    {
        private readonly testdatabase _db;
        public HomeIngController(testdatabase db) => _db = db;

        //Tüm malzeme türlerini döner böylece ekleme çıkarma yapabiliriz.
        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTumMalzemeler()
        {
            var tumu = await _db.malzemeler
                .OrderBy(m => m.ingredient_name)
                .Select(m => new
                {
                    ingredient_id = m.ingredient_id,
                    name = m.ingredient_name,
                    unit = m.ingredient_unit
                })
                .ToListAsync();

            return Ok(tumu);
        }

        // Giriş yapınca sahip olduklarımı almak için.
        [HttpGet]
        public async Task<IActionResult> GetEvdekiler()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var liste = await (
                from e in _db.kullaniciMalzemeleri
                join m in _db.malzemeler on e.ingredient_id equals m.ingredient_id
                where e.user_id == userId
                select new
                {
                    ingredient_id = e.ingredient_id,
                    name = m.ingredient_name,
                    amount = e.amount,
                    unit = m.ingredient_unit
                }
            ).ToListAsync();

            return Ok(liste);
        }

        public class EvdekiMalzemeRequest
        {
            public int ingredient_id { get; set; }
            public decimal amount { get; set; }
        }

        
        [HttpPost]
        public async Task<IActionResult> EkleVeyaGuncelle([FromBody] EvdekiMalzemeRequest req)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var mevcut = await _db.kullaniciMalzemeleri
                .FirstOrDefaultAsync(e => e.user_id == userId && e.ingredient_id == req.ingredient_id);

            if (mevcut != null)
            {
                mevcut.amount = req.amount;
            }
            else
            {
                _db.kullaniciMalzemeleri.Add(new user_ingredient_list
                {
                    user_id = userId,
                    ingredient_id = req.ingredient_id,
                    amount = req.amount
                });
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "Malzeme güncellendi." });
        }

        // Hesaptan malzeme silme
        [HttpDelete("{ingredientId}")]
        public async Task<IActionResult> Sil(int ingredientId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var kayit = await _db.kullaniciMalzemeleri
                .FirstOrDefaultAsync(e => e.user_id == userId && e.ingredient_id == ingredientId);

            if (kayit == null)
                return NotFound();

            _db.kullaniciMalzemeleri.Remove(kayit);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Malzeme silindi." });
        }
    }
}