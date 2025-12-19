using GestionLocationVoitures.DAL.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Ajouter les services MVC
builder.Services.AddControllersWithViews();

// Enregistrement des Repositories pour l'injection de dépendances
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<VehiculeRepository>();
builder.Services.AddScoped<LocationRepository>();
builder.Services.AddScoped<PaiementRepository>();
builder.Services.AddScoped<TypeVehiculeRepository>();
//builder.Services.AddScoped<RapportRepository>();

// IHttpContextAccessor pour accéder à HttpContext dans les vues ou services
builder.Services.AddHttpContextAccessor();

// Configuration de la session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
});

var app = builder.Build();

// Configuration de l'environnement
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activer session et authentification si nécessaire
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Route par défaut
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
