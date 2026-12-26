using System.Security.Claims;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages
{
    [Authorize]
    public class FavorilerModel : BaseButtonedPageModel
    {
        private readonly testdatabase _context;

        public FavorilerModel(testdatabase context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Arama { get; set; }

        public List<recipe_list> Favori_tarifler { get; set; } = new();
        public List<recipe_list> Sonuclar { get; set; } = new();   

        private int KullaniciId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        public async Task OnGetAsync()
        {
            int userId = KullaniciId();

            var favoriIdler = await _context.favoriler
                .Where(f => f.user_id == userId)
                .Select(f => f.recipe_id)
                .ToListAsync();

            Favori_tarifler = await _context.recipes_table
                .Where(r => r.approval && favoriIdler.Contains(r.recipe_id))
                .OrderBy(r => r.recipe_name)
                .ToListAsync();

            if (!string.IsNullOrEmpty(Arama))
            {
                Sonuclar = await _context.recipes_table
                    .Where(r => r.approval
                                && r.recipe_name.Contains(Arama)
                                && !favoriIdler.Contains(r.recipe_id))
                    .OrderBy(r => r.recipe_name)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostEkleAsync(int id)
        {
            int userId = KullaniciId();

            var tarif = await _context.recipes_table.FindAsync(id);
            if (tarif == null || !tarif.approval)
            {
                return NotFound();
            }

            var varMi = await _context.favoriler
                .AnyAsync(f => f.user_id == userId && f.recipe_id == id);

            if (!varMi)
            {
                _context.favoriler.Add(new favourites_list { user_id = userId, recipe_id = id });
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { Arama });
        }

        public async Task<IActionResult> OnPostCikarAsync(int id)
        {
            int userId = KullaniciId();

            var satir = await _context.favoriler
                .FirstOrDefaultAsync(f => f.user_id == userId && f.recipe_id == id);

            if (satir != null)
            {
                _context.favoriler.Remove(satir);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { Arama });
        }
    }
}