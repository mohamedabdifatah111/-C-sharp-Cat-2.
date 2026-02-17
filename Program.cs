using Microsoft.EntityFrameworkCore;
using StudentApplication.Data;

var builder = WebApplication.CreateBuilder(args);

// This line connects your bridge (DbContext) to the connection string you put in appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Apply}/{id?}"); // This makes your form the first thing you see

app.Run();