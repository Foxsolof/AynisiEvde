using System.Security.Claims;
using AynısıEvde.data;
using AynısıEvde.model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AynısıEvde.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly testdatabase _db;
        private readonly IPasswordHasher<kullanıcı> _hasher;
        private readonly IConfiguration _config;

        public AuthController(testdatabase db, IPasswordHasher<kullanıcı> hasher, IConfiguration config)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
        }

        public class AuthRequest
        {
            public string username { get; set; } = "";
            public string email { get; set; } = "";
            public string password { get; set; } = "";
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest req)
        {
            var user = await _db.user_data_table
                .FirstOrDefaultAsync(u => (u.email == req.email || u.username==req.email));
            var ok = false;

            if (user != null)
            {
                bool valid = false;
                try
                {
                    var result = _hasher.VerifyHashedPassword(user, user.password, req.password);
                    ok = result != PasswordVerificationResult.Failed;
                    valid = true;
                }
                catch (FormatException) { }

                // sıkıntı olursa direkt kontrol, hashsiz eski şifreleri yeni formata al
                if (!ok && !valid && user.password == req.password)
                {
                    user.password = _hasher.HashPassword(user, req.password);
                    await _db.SaveChangesAsync();
                    ok = true;
                }
            }

            if (!ok)
                return Unauthorized(new { message = "E-posta veya şifre hatalı." });

            return Ok(BuildResponse(user!));
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.username) || string.IsNullOrWhiteSpace(req.email))
                return BadRequest(new { basarili = false, message = "Kullanıcı adı ve e-posta gerekli." });
            if (!req.email.Contains('@'))
                return BadRequest(new { basarili = false, message = "Geçerli bir e-posta girin." });
            if (req.password.Length < 6)
                return BadRequest(new { basarili = false, message = "Şifre en az 6 karakter olmalı." });

            var exists = await _db.user_data_table
                .AnyAsync(u => u.email == req.email || u.username == req.username);
            if (exists)
                return BadRequest(new { basarili = false, message = "Bu e-posta veya kullanıcı adı zaten kayıtlı." });

            var user = new kullanıcı
            {
                username = req.username.Trim(),
                email = req.email.Trim(),
                privilege_level = "User"   // rol asla istekten alınmaz
            };
            user.password = _hasher.HashPassword(user, req.password);

            _db.user_data_table.Add(user);
            await _db.SaveChangesAsync();

            return Ok(BuildResponse(user));
        }

        // Flutter'ın eski yanıt yapısı + yeni token alanı
        private object BuildResponse(kullanıcı user) => new
        {
            userid = user.user_id,
            name = user.username,
            password = "",
            level = user.privilege_level == "Admin" ? "Admin" : "Client",
            email = user.email,
            token = CreateToken(user)
        };

        private string CreateToken(kullanıcı user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.user_id.ToString()),
                    new Claim(ClaimTypes.Name, user.username),
                    new Claim(ClaimTypes.Role, user.privilege_level)
                }),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };
            return new JsonWebTokenHandler().CreateToken(descriptor);
        }
    }
}