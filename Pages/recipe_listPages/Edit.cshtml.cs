using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AynısıEvde.model;
using AynısıEvde.data;

namespace AynısıEvde.Pages.recipe_listPages;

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

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
            return NotFound();

        var recipe_list = await _context.recipes_table.FirstOrDefaultAsync(m => m.recipe_id == id);
        if (recipe_list is null)
            return NotFound();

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

        return Page();
    }


    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ing_list = await _context.malzemeler.ToListAsync();
            return Page();
        }

        _context.Attach(Recipe_list).State = EntityState.Modified;

        // 1. Veritabanında bu tarife ait mevcut malzemeleri çek
        var mevcutMalzemeler = await _context.recipe_Ingredient_List
            .Where(x => x.recipe_id == Recipe_list.recipe_id)
            .ToListAsync();

        // 2. Artık formdan gelmeyenleri (kullanılmayanları) SİL
        var gelenIdler = Selected.Select(s => s.ingredient_id).ToHashSet();
        var silinecekler = mevcutMalzemeler
            .Where(m => !gelenIdler.Contains(m.ingredient_id))
            .ToList();
        _context.recipe_Ingredient_List.RemoveRange(silinecekler);

        // 3. Gelenleri kontrol et: varsa MİKTARINI GÜNCELLE, yoksa YENİ EKLE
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
                    recipe_id = Recipe_list.recipe_id,
                    ingredient_id = item.ingredient_id,
                    amount = item.amount
                });
            }
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!recipe_listExists(Recipe_list.recipe_id))
                return NotFound();
            else
                throw;
        }

        return RedirectToPage("./Index");
    }

    private bool recipe_listExists(int recipe_id)
    {
        return _context.recipes_table.Any(e => e.recipe_id == recipe_id);
    }
}
