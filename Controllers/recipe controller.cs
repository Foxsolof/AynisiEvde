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

            return Ok(new
            {
                message = "Tarif başarıyla eklendi.",
                recipe_id = newRecipe.recipe_id
            });
        }
    }
}