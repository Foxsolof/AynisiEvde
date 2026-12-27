using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AynısıEvde.Pages
{
    public class SelectWithOptionPageModel : BaseButtonedPageModel
    {
        private readonly testdatabase _context;

        public SelectWithOptionPageModel(testdatabase context)
        {
            _context = context;
        }

        public IList<recipe_list> Recipe_list { get; set; } = default!;
        public IList<recipe_ingredient_list> Recipe_inglist { get; set; } = default!;
        public IList<ingredient_list> ing_list { get; set; } = default!;
        [BindProperty(SupportsGet = true)]
        public int? Selected { get; set; }
        [BindProperty(SupportsGet = true)]
        public String? SelectedName { get; set; }
        public IList<recipe_list> query { get; set; } = default!;
        //sayfa açıldığında ve güncellendiğinde?
        [BindProperty(SupportsGet = true)]
        public List<int> SecilenIdler { get; set; } = new List<int>();
        public IList<category_list> kat_list { get; set; } = default!;
        public IList<recipe_category_list> katfor_list { get; set; } = default!;
        public async Task OnGetAsync()
        {
            SelectedName=SelectedName ?? "";
            Recipe_inglist = await _context.recipe_Ingredient_List.ToListAsync();
            ing_list = await _context.malzemeler.ToListAsync();
            kat_list = await _context.kategoriler.ToListAsync();
            katfor_list = await _context.recipe_category_list.ToListAsync();
            var sorgu = _context.recipes_table
        .Where(r => r.approval == true &&
                    r.recipe_name.ToUpper().Contains(SelectedName.ToUpper()));

            
            if (Selected.HasValue && Selected > 0)
            {
                var matchingRecipeIds = _context.recipe_Ingredient_List
                    .Where(ri => ri.ingredient_id == Selected)
                    .Select(ri => ri.recipe_id);

                sorgu = sorgu.Where(r => matchingRecipeIds.Contains(r.recipe_id));
            }

            
            if (SecilenIdler != null && SecilenIdler.Count > 0)
            {
                var kategoriUyanRecipeIds = _context.recipe_category_list
                    .Where(rc => SecilenIdler.Contains(rc.category_id))
                    .Select(rc => rc.recipe_id);

                sorgu = sorgu.Where(r => kategoriUyanRecipeIds.Contains(r.recipe_id));
            }

            Recipe_list = await sorgu.ToListAsync();
        }
    }
}
