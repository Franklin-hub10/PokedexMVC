using PokeMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// HttpClient 
builder.Services.AddHttpClient<PokeService>(c =>
{
    c.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Ruta por defecto a PokemonController
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pokemon}/{action=Index}/{id?}");

app.Run();
