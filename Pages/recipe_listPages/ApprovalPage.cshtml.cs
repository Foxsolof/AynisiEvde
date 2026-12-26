using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages.recipe_listPages;

[Authorize(Roles = "Admin")]
public class ApprovalPageModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;

    public ApprovalPageModel(testdatabase context)
    {
        _context = context;
    }

    public IList<recipe_list> Recipe_list { get; set; } = default!;
    public IList<kullanıcı> useri { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Recipe_list = await _context.recipes_table.ToListAsync();
        useri = await _context.user_data_table.ToListAsync();
    }

    public async Task<IActionResult> OnPostApprovalAsync(int id)
    {
        var recipe = await _context.recipes_table.FindAsync(id);

        if (recipe == null)
        {
            return NotFound();
        }

        recipe.approval = !recipe.approval;

        await _context.SaveChangesAsync();

        return RedirectToPage();
    }

}
