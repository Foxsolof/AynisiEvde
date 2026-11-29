using AynısıEvde.data;
using Microsoft.EntityFrameworkCore;
using AynısıEvde.model;                                 
using Microsoft.AspNetCore.Authentication.Cookies;       
using Microsoft.AspNetCore.Identity;                    

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(o =>                      
{
    // Admin klasörüne erişimi kısıtlamak için yetkilendirme politikası ekle
    o.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
});
// flutter ile bağlantı için gerekli hizmetler
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//
builder.Services.AddDbContext<testdatabase>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("testdb")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// ---- YENİ BLOK BAŞLANGIÇ: giriş sistemi servisleri ----
builder.Services.AddScoped<IPasswordHasher<kullanıcı>, PasswordHasher<kullanıcı>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/account/login";
        o.AccessDeniedPath = "/account/access_denied";
        o.ExpireTimeSpan = TimeSpan.FromDays(2);
        o.SlidingExpiration = true;
    });

builder.Services.AddAuthorizationBuilder()
    // Admin klasörüne erişimi kısıtlamak için yetkilendirme politikası ekle
    .AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
// ---- YENİ BLOK BİTİŞ ----

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowAll");
app.UseAuthentication();                                 // YENİ (UseAuthorization'dan ÖNCE olmalı)
app.UseAuthorization();
app.MapControllers();
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// ---- YENİ BLOK BAŞLANGIÇ: ilk admini oluştur ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<testdatabase>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<kullanıcı>>();
    var pwd = builder.Configuration["AdminSeed:Password"];

    if (!string.IsNullOrEmpty(pwd) && !db.user_data_table.Any(u => u.privilege_level == "Admin"))
    {
        var admin = new kullanıcı { username = "alidhunter", email = "sonmezaliefe@gmail.com", privilege_level = "Admin" };
        admin.password = hasher.HashPassword(admin, pwd);
        db.user_data_table.Add(admin);
        db.SaveChanges();
    }
}
// ---- YENİ BLOK BİTİŞ ----

app.Run();