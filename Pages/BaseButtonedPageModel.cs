using System.Security.Claims;
using AynısıEvde.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AynısıEvde.Pages
{
    public class BaseButtonedPageModel : PageModel
    {

        protected bool Yetkili(recipe_list tarif)
        {
            if (HttpContext.User.IsInRole("Admin"))
            {
                return true;
            }
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return userId != null && tarif.user_id.ToString() == userId;
        }

        public IActionResult OnPostToggleTheme(int? id)
        {

            string currentTheme = Request.Cookies["theme"] ?? "light";


            string newTheme = currentTheme == "light" ? "dark" : "light";


            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddYears(1),
                HttpOnly = true,
                IsEssential = true,
                Secure = false
            };
            Response.Cookies.Append("theme", newTheme, options);
            if (id.HasValue)
            {
                return RedirectToPage(new { id = id });
            }

            return RedirectToPage();
        }
    }
}