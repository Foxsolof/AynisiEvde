using System.Security.Claims;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : Controller
    {
        private readonly testdatabase access_point;
        public RecipesController(testdatabase context)
        {
            access_point = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecipes()
        {
            var recipes = await access_point.recipes_table
                .Where(r => r.approval)
                .Select(r => new
                {
                    r.recipe_id,
                    r.recipe_name,
                    r.recipe,
                    r.recipe_video,
                    ingredients = access_point.recipe_Ingredient_List.Where(i => i.recipe_id == r.recipe_id)
                    .Select(i => new
                    {
                        name = i.ingredient!.ingredient_name,
                        amount = i.amount,
                        unit = i.ingredient.ingredient_unit
                    }).ToList()
                }).ToListAsync();

            return Ok(recipes);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> AddRecipe(RecipeRequest request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Unauthorized();

            var links = new List<recipe_ingredient_list>();
            foreach (var item in request.ingredients)
            {
                var ingredient = await access_point.malzemeler
                    .FirstOrDefaultAsync(i => i.ingredient_name == item.name
                                           && i.ingredient_unit == item.unit);

                if (ingredient == null)
                    return BadRequest($"HATA,MALZEME YOK: {item.name}");

                links.Add(new recipe_ingredient_list
                {
                    ingredient_id = ingredient.ingredient_id,
                    amount = item.amount
                });
            }

            var newRecipe = new recipe_list
            {
                recipe_name = request.recipe_name,
                recipe = request.recipe,
                recipe_video = request.recipe_video ?? "",
                user_id = userId,
                approval = false
            };

            access_point.recipes_table.Add(newRecipe);
            await access_point.SaveChangesAsync();

            foreach (var link in links)
            {
                link.recipe_id = newRecipe.recipe_id;
                access_point.recipe_Ingredient_List.Add(link);
            }
            await access_point.SaveChangesAsync();
            if (request.category_ids != null && request.category_ids.Count > 0)
            {
                foreach (var katId in request.category_ids.Distinct())
                {
                    access_point.recipe_category_list.Add(new recipe_category_list
                    {
                        recipe_id = newRecipe.recipe_id,
                        category_id = katId
                    });
                }
            }
            await access_point.SaveChangesAsync();

            return Ok(new
            {
                message = "Tarif başarıyla eklendi.",
                recipe_id = newRecipe.recipe_id
            });
        }



        private async Task<bool> AdminMiAsync()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                return false;

            
            var user = await access_point.user_data_table.FindAsync(userId);
            return user != null &&
                   string.Equals(user.privilege_level, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        [HttpGet("all")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetAllRecipesForAdmin()
        {
            if (!await AdminMiAsync())
                return Forbid(); // 403 Forbidden: Admin değilse kesinlikle engel

            var recipes = await access_point.recipes_table
                .OrderBy(r => r.approval)
                .Select(r => new
                {
                    r.recipe_id,
                    r.recipe_name,
                    r.recipe,
                    r.recipe_video,
                    r.approval,
                    r.user_id,
                    ingredients = access_point.recipe_Ingredient_List
                        .Where(i => i.recipe_id == r.recipe_id)
                        .Select(i => new
                        {
                            name = i.ingredient!.ingredient_name,
                            amount = i.amount,
                            unit = i.ingredient.ingredient_unit
                        }).ToList()
                }).ToListAsync();

            return Ok(recipes);
        }

        [HttpPut("{id}/approval")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> SetApproval(int id, [FromBody] bool approved)
        {
            if (!await AdminMiAsync())
                return Forbid(); // 403 Forbidden: Admin değilse onay/red işlemi yapamaz

            var recipe = await access_point.recipes_table.FindAsync(id);
            if (recipe == null)
                return NotFound("Tarif bulunamadı.");

            recipe.approval = approved;
            await access_point.SaveChangesAsync();

            return Ok(new
            {
                message = approved ? "Tarif onaylandı." : "Tarifin onayı kaldırıldı.",
                recipe_id = recipe.recipe_id,
                approval = recipe.approval
            });
        }


        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var kategoriler = await access_point.kategoriler
                .Select(k => new
                {
                    category_id = k.category_id,
                    category_name = k.category_name
                })
                .ToListAsync();

            return Ok(kategoriler);
        }

    }
}