using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AynısıEvde.model;
using AynısıEvde.data;

namespace AynısıEvde.Pages.recipe_listPages;

[Authorize]
public class DetailsModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;
    public DetailsModel(testdatabase context)
    {
        _context = context;
    }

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
}