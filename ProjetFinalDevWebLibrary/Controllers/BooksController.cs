using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class BooksController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index(string? search)
        {
            var query = context.Books.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(b => b.Title.Contains(search));
            }

            ViewData["Search"] = search;
            var allBooks = await query.ToListAsync();
            return View(allBooks);
        }

      
    }
}
