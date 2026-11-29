using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages.account
{
    public class LoginModel : BaseButtonedPageModel
    {
        private readonly testdatabase _db;
        private readonly IPasswordHasher<kullanıcı> _hasher;

        public LoginModel(testdatabase db, IPasswordHasher<kullanıcı> hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Kullanıcı adı gerekli")]
            public string Username { get; set; } = "";

            [Required(ErrorMessage = "Şifre gerekli")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            public bool RememberMe { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (!ModelState.IsValid) return Page();

            var user = await _db.user_data_table
                .FirstOrDefaultAsync(u => u.username == Input.Username);
            var ok = false;

            if (user != null)
            {
                bool looksHashed = false;
                try
                {
                    var result = _hasher.VerifyHashedPassword(user, user.password, Input.Password);
                    ok = result != PasswordVerificationResult.Failed;
                    looksHashed = true;
                }
                catch (FormatException)
                {
                    // Eski kayıt düz metin olabilir, aşağıda kontrol edilecek
                }

                // Geçiş: eski düz metin şifre eşleşirse hemen hash'leyip kaydet
                if (!ok && !looksHashed && user.password == Input.Password)
                {
                    user.password = _hasher.HashPassword(user, Input.Password);
                    await _db.SaveChangesAsync();
                    ok = true;
                }
            }

            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return Page();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user!.user_id.ToString()),
                new(ClaimTypes.Name, user.username),
                new(ClaimTypes.Role, user.privilege_level)
            };
            var principal = new ClaimsPrincipal(
                new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

            await HttpContext.SignInAsync(principal,
                new AuthenticationProperties { IsPersistent = Input.RememberMe });

            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
        }
    }
}