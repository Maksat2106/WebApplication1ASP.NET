using Microsoft.AspNetCore.Mvc;

namespace WebApplication1ASP.NET.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Сәлем ASP.NET!");
        }

        // Добавляем метод Privacy
        public IActionResult Privacy()
        {
            return View();
        }
    }
}