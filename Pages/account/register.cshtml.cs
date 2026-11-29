using System.ComponentModel.DataAnnotations;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AynısıEvde.Pages.account
{
    public class RegisterModel : BaseButtonedPageModel
    {
        private readonly testdatabase _db;
        private readonly IPasswordHasher<kullanıcı> _hasher;

        public RegisterModel(testdatabase db, IPasswordHasher<kullanıcı> hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "Kullanıcı adı gerekli")]
            [StringLength(100)]
            public string Username { get; set; } = "";

            [Required(ErrorMessage = "E-posta gerekli")]
            [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Şifre gerekli")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalı")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor")]
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; } = "";
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var exists = await _db.user_data_table
                .AnyAsync(u => u.username == Input.Username || u.email == Input.Email);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Bu kullanıcı adı veya e-posta zaten kayıtlı.");
                return Page();
            }

            var user = new kullanıcı
            {
                username = Input.Username,
                email = Input.Email,
                privilege_level = "User"   // rol sabit durmalı
            };
            user.password = _hasher.HashPassword(user, Input.Password);

            _db.user_data_table.Add(user);
            await _db.SaveChangesAsync();

            return RedirectToPage("Login");
        }
    }
}