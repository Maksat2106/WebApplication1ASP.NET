using Microsoft.EntityFrameworkCore;
using WebApplication1ASP.NET.Data;

var builder = WebApplication.CreateBuilder(args);

// Подключаем контроллеры с видами
builder.Services.AddControllersWithViews();

// Регистрируем DbContext с правильными опциями
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// *** АВТОМАТИЧЕСКОЕ СОЗДАНИЕ БАЗЫ ДАННЫХ (ЕСЛИ ЕЁ НЕТ) ***
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated(); // создаст базу, если её нет
}
// *****************************************************

app.UseRouting();

// Маршрут по умолчанию – лучше направить на список событий (Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Events}/{action=Index}/{id?}");

app.Run();