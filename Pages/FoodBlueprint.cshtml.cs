using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages
{
    public class FoodBlueprintModel : BaseButtonedPageModel
    {
        public string Name { get; set; } = "";
        public string User { get; set; } = "";
        public string Ingredients { get; set; } = "";
        public string description = "";
        public string videourl = "";

        public int TarifId { get; set; }
        public bool Favoride { get; set; }
        public bool Onayli { get; set; }

        public IList<recipe_category_list> katfor_list { get; set; } = default!;
        public IList<category_list> kat_list { get; set; } = default!;

        private readonly testdatabase db;

        public FoodBlueprintModel(testdatabase _db)
        {
            db = _db;
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            int targetid = id ?? 1;
            katfor_list = await db.recipe_category_list.ToListAsync();
            kat_list = await db.kategoriler.ToListAsync();
            var rec = await db.recipes_table.FirstOrDefaultAsync(m => m.recipe_id == targetid);
            if (rec is null)
            {
                return NotFound();
            }
            if (!rec.approval && !Yetkili(rec))
            {
                return NotFound();
            }
            var ing = await db.recipe_Ingredient_List
                .Include(x => x.ingredient)
                .Where(x => x.recipe_id == targetid)
                .ToListAsync();

            videourl = rec.recipe_video;
            string emote = " \U0001f962 ";
            string currentTheme = Request.Cookies["theme"] ?? "light";
            if (currentTheme != "light")
            {
                emote = "🍽";
            }
            emote = emote + " ";
            Name = rec.recipe_name;
            User = "username";

            if (ing.Count > 0)
            {
                Ingredients = ing[0].amount + " " + ing[0].ingredient?.ingredient_unit + " " + ing[0].ingredient?.ingredient_name;
                for (int i = 1; i < ing.Count; i++)
                {
                    Ingredients += "\n" + ing[i].amount + " " + ing[i].ingredient?.ingredient_unit + " " + ing[i].ingredient?.ingredient_name;
                }
            }
            else
            {
                Ingredients = "Malzemeleri kendiniz anlayın";
            }
            string new_ing = emote;
            for (int i = 0; i < Ingredients.Length; i++)
            {
                new_ing += Ingredients[i];
                if (Ingredients[i] == '\n')
                {
                    new_ing += emote;
                }
            }
            Ingredients = new_ing;

            description = rec.recipe;
            string new_desc = "1. ";
            int count = 1;
            for (int i = 0; i < description.Length; i++)
            {
                new_desc += description[i];
                if (description[i] == '\n')
                {
                    count++;
                    new_desc += count.ToString() + ". ";
                }
            }
            description = new_desc;

            // favori yıldızı için
            TarifId = targetid;
            Onayli = rec.approval;
            if (int.TryParse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                Favoride = await db.favoriler.AnyAsync(f => f.user_id == userId && f.recipe_id == targetid);
            }

            return Page();
        }

        // yıldıza basınca: favorideyse çıkarır, değilse ekler
        public async Task<IActionResult> OnPostFavoriAsync(int id)
        {
            if (!int.TryParse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return RedirectToPage("/Account/Login");
            }

            var satir = await db.favoriler.FirstOrDefaultAsync(f => f.user_id == userId && f.recipe_id == id);

            if (satir != null)
            {
                db.favoriler.Remove(satir);
            }
            else
            {
                var tarif = await db.recipes_table.FindAsync(id);
                if (tarif == null || !tarif.approval)
                {
                    return NotFound();
                }
                db.favoriler.Add(new favourites_list { user_id = userId, recipe_id = id });
            }

            await db.SaveChangesAsync();
            return RedirectToPage(new { id });
        }
    }
}