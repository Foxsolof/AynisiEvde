using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AynısıEvde.model;
using AynısıEvde.data;

namespace AynısıEvde.Pages.recipe_listPages;

[Authorize]
public class EditModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;

    public EditModel(testdatabase context)
    {
        _context = context;
    }

    [BindProperty]
    public recipe_list Recipe_list { get; set; } = default!;
    public class SecilenMalzeme
    {
        public int ingredient_id { get; set; }
        public string? ingredient_name { get; set; }
        public decimal amount { get; set; }
    }

    [BindProperty]
    public List<SecilenMalzeme> Selected { get; set; } = new();
    public IList<ingredient_list> ing_list { get; set; } = default!;
    [BindProperty]
    public List<int> SecilenIdler { get; set; } = new List<int>();
    public IList<category_list> kat_list { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
            return NotFound();

        var recipe_list = await _context.recipes_table.FirstOrDefaultAsync(m => m.recipe_id == id);
        if (recipe_list is null)
            return NotFound();

        if (!Yetkili(recipe_list))
            return Forbid();

        Recipe_list = recipe_list;

        ing_list = await _context.malzemeler.ToListAsync();

        Selected = await (
            from ri in _context.recipe_Ingredient_List
            join m in _context.malzemeler on ri.ingredient_id equals m.ingredient_id
            where ri.recipe_id == Recipe_list.recipe_id
            select new SecilenMalzeme
            {
                ingredient_id = ri.ingredient_id,
                ingredient_name = m.ingredient_name,
                amount = ri.amount
            }
        ).ToListAsync();

        kat_list = await _context.kategoriler.ToListAsync();

        SecilenIdler = await _context.recipe_category_list
            .Where(rc => rc.recipe_id == Recipe_list.recipe_id)
            .Select(rc => rc.category_id)
            .ToListAsync();


        return Page();
    }


    public async Task<IActionResult> OnPostAsync()
    {
        // önce veritabanındaki asıl kaydı bul ve yetkiyi kontrol et
        var tarif = await _context.recipes_table.FindAsync(Recipe_list.recipe_id);
        if (tarif is null)
            return NotFound();

        if (!Yetkili(tarif))
            return Forbid();

        if (!ModelState.IsValid)
        {
            ing_list = await _context.malzemeler.ToListAsync();
            return Page();
        }

        tarif.recipe_name = Recipe_list.recipe_name;
        tarif.recipe = Recipe_list.recipe;
        tarif.recipe_video = Recipe_list.recipe_video;

        var mevcutMalzemeler = await _context.recipe_Ingredient_List
            .Where(x => x.recipe_id == tarif.recipe_id)
            .ToListAsync();

        var gelenIdler = Selected.Select(s => s.ingredient_id).ToHashSet();
        var silinecekler = mevcutMalzemeler
            .Where(m => !gelenIdler.Contains(m.ingredient_id))
            .ToList();
        _context.recipe_Ingredient_List.RemoveRange(silinecekler);

        foreach (var item in Selected)
        {
            var mevcut = mevcutMalzemeler.FirstOrDefault(m => m.ingredient_id == item.ingredient_id);
            if (mevcut != null)
            {
                mevcut.amount = item.amount;
            }
            else
            {
                _context.recipe_Ingredient_List.Add(new recipe_ingredient_list
                {
                    recipe_id = tarif.recipe_id,
                    ingredient_id = item.ingredient_id,
                    amount = item.amount
                });
            }
        }

        await _context.SaveChangesAsync();
        var mevcutKategoriler = await _context.recipe_category_list
    .Where(x => x.recipe_id == tarif.recipe_id)
    .ToListAsync();

        _context.recipe_category_list.RemoveRange(mevcutKategoriler);

        foreach (var katId in SecilenIdler)
        {
            _context.recipe_category_list.Add(new recipe_category_list // model sınıfının adı neyse onu yaz
            {
                recipe_id = tarif.recipe_id,
                category_id = katId
            });
        }
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
