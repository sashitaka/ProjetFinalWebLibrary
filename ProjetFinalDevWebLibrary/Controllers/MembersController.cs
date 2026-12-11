using Microsoft.AspNetCore.Mvc;
using ProjetFinalDevWebLibrary.Data;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class MembersController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
