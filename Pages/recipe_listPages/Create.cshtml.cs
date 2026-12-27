using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AynısıEvde.Pages.recipe_listPages;

public class CreateModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;
    
    public class SecilenMalzeme
    {
        public int ingredient_id { get; set; }
        public decimal amount { get; set; }
    }

    [BindProperty]
    public List<SecilenMalzeme> Selected { get; set; } = new();
    public IList<ingredient_list> ing_list { get; set; } = default!;
    [BindProperty]
    public List<int> SecilenIdler { get; set; } = new List<int>();
    public IList<category_list> kat_list { get; set; } = default!;



    public CreateModel(testdatabase context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out _))
        {
            ModelState.AddModelError(string.Empty, "Tarif eklemek için giriş yapmalısınız.");
            // İstersen direkt yönlendirebilirsin:
            // return RedirectToPage("/Login"); // kendi giriş sayfanın yolu
        }

        ing_list = await _context.malzemeler.ToListAsync();
        kat_list=await _context.kategoriler.ToListAsync();
        return Page();
    }

    [BindProperty]
    public recipe_list Recipe_list { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out int userId))
        {
            ModelState.AddModelError(string.Empty, "Tarif eklemek için giriş yapmalısınız.");
            ing_list = await _context.malzemeler.ToListAsync();
            return Page();
        }

        if (!ModelState.IsValid)
        {
            ing_list = await _context.malzemeler.ToListAsync();
            return Page();
        }

        // Giriş yapan kullanıcının ID'sini otomatik ata
        Recipe_list.user_id = userId;
        Recipe_list.approval = false;
       
        _context.recipes_table.Add(Recipe_list);
        
        
        await _context.SaveChangesAsync();

        recipe_ingredient_list[] x = new recipe_ingredient_list[Selected.Count];
        for (int i = 0; i < x.Length; i++)
        {
            x[i] = new recipe_ingredient_list();
            x[i].amount = Selected[i].amount;
            x[i].ingredient_id = Selected[i].ingredient_id;
            x[i].recipe_id = Recipe_list.recipe_id;
        }
        for (int i = 0; i < x.Length; i++)
        {
            _context.recipe_Ingredient_List.Add(x[i]);
        }
        await _context.SaveChangesAsync();

        recipe_category_list[] xo = new recipe_category_list[SecilenIdler.Count];
        for (int i = 0; i < xo.Length; i++)
        {
            xo[i] = new recipe_category_list();
            xo[i].category_id = SecilenIdler[i];
            xo[i].recipe_id = Recipe_list.recipe_id;
        }
        for (int i = 0; i < x.Length; i++)
        {
            _context.recipe_category_list.Add(xo[i]);
        }
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
