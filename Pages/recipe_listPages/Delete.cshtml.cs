using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AynısıEvde.model;
using AynısıEvde.data;

namespace AynısıEvde.Pages.recipe_listPages;

[Authorize]
public class DeleteModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;

    public DeleteModel(testdatabase context)
    {
        _context = context;
    }

    [BindProperty]
    public recipe_list Recipe_list { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var recipe_list = await _context.recipes_table.FirstOrDefaultAsync(m => m.recipe_id == id);
        if (recipe_list is null)
        {
            return NotFound();
        }

        if (!Yetkili(recipe_list))
        {
            return Forbid();
        }

        Recipe_list = recipe_list;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var recipe_list = await _context.recipes_table.FindAsync(id);
        if (recipe_list != null)
        {
            if (!Yetkili(recipe_list))
            {
                return Forbid();
            }

            _context.recipes_table.Remove(recipe_list);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}