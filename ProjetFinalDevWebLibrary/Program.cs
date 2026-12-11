using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using ProjetFinalDevWebLibrary.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//connecter context a la DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SmartLibraryDB")));

var app = builder.Build();


//quand un pc run le program pour la premiere fois ca va creer la structure de la DB et ajouter la seule et unique library card
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();   // creates the database and tables if they don't exist

    if (!db.LibraryCards.Any())
    {
        db.LibraryCards.Add(new LibraryCard { Balance = 0m, IsActive = true });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
