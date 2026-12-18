using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class LibraryCardsController(AppDbContext context) : Controller
    {
        //page pour voir les details du compte
        public async Task<IActionResult> Index()
        {
            //get la carte de la DB, il existe une seule carte car je n'ai pas implementer de login et plusieurs users sorry
            var card = await context.LibraryCards.AsNoTracking().FirstOrDefaultAsync();
            if (card == null)
            {
                return NotFound();
            }

            //get la liste des fines et de payments pour les montrer sur la page
            card.Fines = await context.Fines.Where(f => f.LibraryCardId == card.LibraryCardId).OrderByDescending(f => f.FineId).ToListAsync();
            card.Payments = await context.Payments.Where(p => p.LibraryCardId == card.LibraryCardId).OrderByDescending(p => p.PaymentDate).ToListAsync();

            return View(card);
        }
    }
}
