using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AynısıEvde.Pages.recipe_listPages;

public class IndexModel : BaseButtonedPageModel
{
    private readonly testdatabase _context;

    public IndexModel(testdatabase context)
    {
        _context = context;
    }

    public IList<recipe_list> Recipe_list { get; set; } =  new List<recipe_list>();

    public async Task OnGetAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out int userId))
        {
            ModelState.AddModelError(string.Empty, "Tariflerinizi Listelemek için giriş yapmalısınız.");

        }
        else
        {
            Recipe_list = await _context.recipes_table
                .Where(r => r.user_id == userId)
                .ToListAsync();
        }
    }
    
}
