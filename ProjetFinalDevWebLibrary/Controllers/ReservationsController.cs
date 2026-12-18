using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using ProjetFinalDevWebLibrary.Models;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class ReservationsController(AppDbContext context) : Controller
    {
        //action index on retourne la liste des reservation en ordre de status et de date de reservation
        public async Task<IActionResult> Index()
        {
            var reservations = await context.Reservations
                .AsNoTracking()
                .Include(r => r.Book)
                .OrderBy(r => r.Status)
                .ThenByDescending(r => r.ReservationDate)
                .ToListAsync();

            return View(reservations);
        }


        //ACtion pour reserver un livre
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int id)
        {
            //on get le book avec son ID
            var book = await context.Books.FindAsync(id);
            if (book == null || book.Status != Book.BookStatus.Borrowed)
            {
                return NotFound();
            }

            //check si le livre est deja reserver grace a son statut dans la DB
            var dejaReserver = await context.Reservations.AnyAsync(r =>
                r.BookId == id && r.Status == Reservation.ReservationStatus.Pending);

            //s'il est pas reserve, on ajoute une nouvelle reservation dans la DB
            if (!dejaReserver)
            {
                context.Reservations.Add(new Reservation
                {
                    BookId = id,
                    ReservationDate = DateTime.Now,
                    Status = Models.Reservation.ReservationStatus.Pending
                });
            }

            //sauve les changement et redirect dans la page de reservation
            await context.SaveChangesAsync();
            return RedirectToAction("Index", "Reservations");
        }


        //action pour cancel les reservation faites
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            //get la reservation avec ID et on verifie qu'elle bien en status pending
            var reservation = await context.Reservations.FirstOrDefaultAsync(r =>
                r.ReservationId == id && r.Status == Reservation.ReservationStatus.Pending);

            if (reservation== null)
            {
                return NotFound();
            }

            //modifie son status as cancelled
            reservation.Status = Models.Reservation.ReservationStatus.Cancelled;

            //sauve les changerments
            await context.SaveChangesAsync();

            //javascript pour garder le front end interactif sans avoir a reload la page
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Ok();
            }

            return RedirectToAction("Index", "Reservations");
        }
    }
}
