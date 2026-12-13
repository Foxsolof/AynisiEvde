using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages
{
    //giriş yapmayan gelmesin diye authorize
    [Authorize]
    public class evdevarModel : PageModel
    {

        private readonly testdatabase _context;

        public evdevarModel(testdatabase context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Arama { get; set; }
        public bool isdebug { get; set; } = false;

        public List<ingredient_list> evdekiler_liste { get; set; } = new();   
        public List<ingredient_list> Sonuclar { get; set; } = new();                // aramadan çıkanlar (evde olmayanlar)
        public List<recipe_list> Yapilabilir_yemekler { get; set; } = new();        // evdeki malzemelerle yapılabilen tarifler
        public string? Mesaj { get; set; }    // debug mesajı

        private async Task<kullanıcı?> kullanıcıbul()
        {
            var ad = User.Identity?.Name;
            return await _context.user_data_table
                .FirstOrDefaultAsync(k => k.username == ad);
        }

        private async Task listedoldur(kullanıcı kullanici)
        {
            // evdeki malzemeleri alma
            var satirlar = await _context.kullaniciMalzemeleri
                .Where(k => k.user_id == kullanici.user_id)
                .ToListAsync();

            //Her satırın malzemesini FindAsync ile bul ve listeye ekle
            var evdekiIdler = new List<int>();
            foreach (var satir in satirlar)
            {
                var malzeme = await _context.malzemeler.FindAsync(satir.ingredient_id);
                //if normalde gereksiz ama veritabanında eski veya sıkıntılı girdiler olduğundan var
                if (malzeme != null)
                {
                    evdekiler_liste.Add(malzeme);
                    evdekiIdler.Add(malzeme.ingredient_id);
                }
            }
            //malzeme ada göre sırala(daha güzel görünüyor bence)
            evdekiler_liste = evdekiler_liste.OrderBy(m => m.ingredient_name).ToList();

            //malzeme arama
            if (!string.IsNullOrEmpty(Arama))
            {
                var bulunanlar = await _context.malzemeler
                    .Where(m => m.ingredient_name.Contains(Arama))
                    .OrderBy(m => m.ingredient_name)
                    .ToListAsync();
                //evde yoksa listele varsa geç
                foreach (var malzeme in bulunanlar)
                {
                    if (!evdekiIdler.Contains(malzeme.ingredient_id))
                    {
                        Sonuclar.Add(malzeme);
                    }
                }
            }
            var tarifler = await _context.recipes_table
                .Where(t => t.approval)
                .OrderBy(t => t.recipe_name)
                .ToListAsync();

            foreach (var tarif in tarifler)
            {
                // Bu tarifin malzeme satırları (recipe_ingredient_list tablosu)
                var tarifMalzemeleri = await _context.recipe_Ingredient_List
                    .Where(r => r.recipe_id == tarif.recipe_id)
                    .ToListAsync();


                // malzeme varmı diye bakma
                bool hepsivar = true;
                foreach (var tm in tarifMalzemeleri)
                {
                    if (!evdekiIdler.Contains(tm.ingredient_id))
                    {
                        hepsivar = false;   
                    }
                }
                if (hepsivar)
                {
                    Yapilabilir_yemekler.Add(tarif);
                }
            }
        }

        // Sayfa açılınca çalışır
        public async Task<IActionResult> OnGetAsync()
        {
            var kullanici = await kullanıcıbul();
            if (kullanici == null)
            {
                return NotFound();
            }

            await listedoldur(kullanici);
            return Page();
        }

        //malzemeyi kullanıcının listesine ekler
        public async Task<IActionResult> OnPostEkleAsync(int id)
        {
            var kullanici = await kullanıcıbul();
            var malzeme = await _context.malzemeler.FindAsync(id);
            if (kullanici == null || malzeme == null)
            {
                return NotFound();
            }

            // Zaten ekliyse tekrar ekleme (aynı malzeme iki kez olamaz)
            var varMi = await _context.kullaniciMalzemeleri
                .AnyAsync(k => k.user_id == kullanici.user_id && k.ingredient_id == id);

            if (!varMi)
            {
                _context.kullaniciMalzemeleri.Add(new user_ingredient_list
                {
                    user_id = kullanici.user_id,
                    ingredient_id = id
                });
                await _context.SaveChangesAsync();
            }

            Mesaj = $"\"{malzeme.ingredient_name}\" evdekiler_listee eklendi.";
            await listedoldur(kullanici);
            return Page();
        }

        //malzemeyi kullanıcının listesinden silme
        public async Task<IActionResult> OnPostCikarAsync(int id)
        {
            var kullanici = await kullanıcıbul();
            var malzeme = await _context.malzemeler.FindAsync(id);
            if (kullanici == null || malzeme == null)
            {
                return NotFound();
            }

            var satir = await _context.kullaniciMalzemeleri
                .FirstOrDefaultAsync(k => k.user_id == kullanici.user_id && k.ingredient_id == id);

            if (satir != null)
            {
                _context.kullaniciMalzemeleri.Remove(satir);
                await _context.SaveChangesAsync();
            }

            Mesaj = $"\"{malzeme.ingredient_name}\" evdekiler_listeden çıkarıldı.";
            await listedoldur(kullanici);
            return Page();
        }
    }
}