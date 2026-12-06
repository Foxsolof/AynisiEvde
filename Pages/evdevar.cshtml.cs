using System.Security.Claims;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages
{
    // Kullanıcının evindeki malzemeler (var/yok). Giriş yapmamış biri açamaz.
    [Authorize]
    public class evdevarModel : PageModel
    {
        private readonly testdatabase _db;
        public evdevarModel(testdatabase db) { _db = db; }

        // Listedeki satır: malzeme ve kullanıcıda var mı (Has)
        public record IngredientRow(int Id, string Name, string Unit, bool Has);

        public List<IngredientRow> Ingredients { get; set; } = new();

        // Formda işaretlenen malzemelerin numaraları
        [BindProperty] public List<int> SelectedIds { get; set; } = new();
        public string? Message { get; set; }

        // Giriş yapmış kullanıcının numarası (giriş çerezinden)
        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Tüm malzemeleri listeler, kullanıcıda olanları işaretli getirir
        public async Task OnGetAsync()
        {
            var uid = UserId;
            var owned = (await _db.kullaniciMalzemeleri
                .Where(u => u.user_id == uid)
                .Select(u => u.ingredient_id)
                .ToListAsync()).ToHashSet();

            var all = await _db.malzemeler.OrderBy(i => i.ingredient_name).ToListAsync();
            Ingredients = all
                .Select(i => new IngredientRow(i.ingredient_id, i.ingredient_name,
                                               i.ingredient_unit, owned.Contains(i.ingredient_id)))
                .ToList();
        }

        // "Kaydet": veritabanını işaretlenenlerle birebir aynı hale getirir
        public async Task<IActionResult> OnPostAsync()
        {
            var uid = UserId;

            // Sadece gerçekten var olan malzeme numaralarını kabul et
            var validIds = (await _db.malzemeler.Select(i => i.ingredient_id).ToListAsync()).ToHashSet();
            var wanted = SelectedIds.Where(validIds.Contains).ToHashSet();

            var rows = await _db.kullaniciMalzemeleri.Where(u => u.user_id == uid).ToListAsync();

            // İşareti kaldırılanları sil
            _db.kullaniciMalzemeleri.RemoveRange(rows.Where(r => !wanted.Contains(r.ingredient_id)));

            // Yeni işaretlenenleri ekle (miktar artık önemli değil, 1 yazılır)
            var have = rows.Select(r => r.ingredient_id).ToHashSet();
            foreach (var id in wanted.Where(id => !have.Contains(id)))
            {
                _db.kullaniciMalzemeleri.Add(new user_ingredient_list
                {
                    user_id = uid,
                    ingredient_id = id,
                    amount = 1
                });
            }

            await _db.SaveChangesAsync();
            Message = "Malzemelerin kaydedildi.";
            return RedirectToPage();
        }
    }
}