using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class LoansController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var loans = await context.Loans
                .AsNoTracking()
                .Include(l => l.Book)
                .Where(l => l.ReturnDate == null)
                .OrderBy(l => l.DueDate)
                .ToListAsync();

            return View(loans);
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int id)
        {
            //verification que la carte library existe et est active
            var libraryCard = await context.LibraryCards.FindAsync(1);
            if (libraryCard == null)
            {
                return StatusCode(409, "Aucune library card trouvée");
            }
            else if (libraryCard.IsActive == false)
            {
                return StatusCode(409, "Votre carte n'est pas active");
            }

            //verifier nbr de livre deja emprunté et le solde de la carte
            var nbrActiveLoans = await context.Loans.CountAsync(l => l.Status == Models.Loan.LoanStatus.Active);
            if(nbrActiveLoans >= 10)
            {
                return StatusCode(409, "Vous pouvez seulement emprunter 10 livres en même temps");
            }


            var book = await context.Books.FindAsync(id);
            if (book != null)
            {
                if (book.Status == Models.Book.BookStatus.Available || book.Status == Models.Book.BookStatus.Reserved)
                {
                    book.Status = Models.Book.BookStatus.Borrowed;
                    context.Loans.Add(new Models.Loan
                    {
                        BookId = book.BookId,
                        BorrowDate = DateTime.Now,
                        DueDate = DateTime.Now.AddDays(15),
                        ReturnDate = null,
                        Status = Models.Loan.LoanStatus.Active
                    });

                    await context.SaveChangesAsync();

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Ok();
                    }
                }

                    return RedirectToAction("Index", "Books");
                
            }
            else
            {
                return NotFound();
            }
            
        }

        //Action pour retourner un livre emprunte
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id)
        {
            //on trouve l'empreunt et le livre associer
            var loan = await context.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.LoanId == id);

            if (loan != null && loan.Status == Models.Loan.LoanStatus.Active)
            {
                loan.Status = Models.Loan.LoanStatus.Returned;
                loan.ReturnDate = DateTime.Now;

                if (loan.Book != null)
                {
                    //chercher la reservfation la plus ancienne pour le livre
                    var nextReservation = await context.Reservations
                        .Where(r => r.BookId == loan.BookId && r.Status == Models.Reservation.ReservationStatus.Pending)
                        .OrderBy(r => r.ReservationDate)
                        .FirstOrDefaultAsync();


                    //on verifie si le livre est reserve ou non
                    if(nextReservation != null)
                    {
                        //si oui, on change le status du livre a reserve et on change le status de la reservation associer a completed
                        loan.Book.Status = Models.Book.BookStatus.Reserved;
                        nextReservation.Status = Models.Reservation.ReservationStatus.Completed;
                    }
                    else
                    {
                        //else on remet le livre available
                        loan.Book.Status = Models.Book.BookStatus.Available;
                    }
                }

                await context.SaveChangesAsync();


                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Ok();
                }
                return RedirectToAction("Index", "Books");
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Renew(int id)
        {
            //s'assure que l'empreut existe
            var loan = await context.Loans.FirstOrDefaultAsync(l => l.LoanId == id && l.Status == Models.Loan.LoanStatus.Active);
            if(loan == null)
            {
                return NotFound();
            }

            //check si le livre est reserve si oui on affiche message d'erreur
            var possibleReservation = await context.Reservations.AnyAsync(r => 
            r.BookId == loan.BookId &&
            r.Status == Models.Reservation.ReservationStatus.Pending);

            if (possibleReservation)
            {
                return StatusCode(409, "Ce livre est reserve et ne peut pas etre reserver");
            }

            //sinon on ajoute 15 jours a la due date
            loan.DueDate = loan.DueDate.AddDays(15);
            await context.SaveChangesAsync();


            //JSon pour que l'update des jours sur la page se fasse sans reload la page
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var daysLeft = (loan.DueDate.Date - DateTime.Today).Days;
                return Json(new { dueDate = loan.DueDate.ToString("MMM dd, yyyy"), daysLeft });
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
