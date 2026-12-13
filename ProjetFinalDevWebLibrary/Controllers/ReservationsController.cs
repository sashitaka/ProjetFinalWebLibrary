using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using ProjetFinalDevWebLibrary.Models;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class ReservationsController(AppDbContext context) : Controller
    {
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int id)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null || book.Status != Book.BookStatus.Borrowed)
            {
                return NotFound();
            }

            var dejaReserver = await context.Reservations.AnyAsync(r =>
                r.BookId == id && r.Status == Reservation.ReservationStatus.Pending);

            if (!dejaReserver)
            {
                context.Reservations.Add(new Reservation
                {
                    BookId = id,
                    ReservationDate = DateTime.Now,
                    Status = Models.Reservation.ReservationStatus.Pending
                });
            }

            await context.SaveChangesAsync();
            return RedirectToAction("Index", "Reservations");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await context.Reservations.FirstOrDefaultAsync(r =>
                r.ReservationId == id && r.Status == Reservation.ReservationStatus.Pending);

            if (reservation== null)
            {
                return NotFound();
            }

            reservation.Status = Models.Reservation.ReservationStatus.Cancelled;
            await context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Ok();
            }

            return RedirectToAction("Index", "Reservations");
        }
    }
}
