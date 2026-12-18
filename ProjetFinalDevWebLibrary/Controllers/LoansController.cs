using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class LoansController(AppDbContext context) : Controller
    {
        //action qui montre la liste d'empreunt fait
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
        

        //le boutton borrow qui est dans la liste de livre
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


            //get le livre de la DB avec son ID
            var book = await context.Books.FindAsync(id);
            if (book != null)
            {
                //s'assure que le livre est disponible ou reserver pour pouvoir l'emprunter
                if (book.Status == Models.Book.BookStatus.Available || book.Status == Models.Book.BookStatus.Reserved)
                {
                    //change le status du livre a emprunter et ajoute un nouvel emprunt dans la DB
                    book.Status = Models.Book.BookStatus.Borrowed;
                    context.Loans.Add(new Models.Loan
                    {
                        BookId = book.BookId,
                        BorrowDate = DateTime.Now,
                        DueDate = DateTime.Now.AddDays(15),
                        ReturnDate = null,
                        Status = Models.Loan.LoanStatus.Active
                    });

                    //sauver
                    await context.SaveChangesAsync();


                    //javascript pour garder le front end interactif sans avoir a reload la page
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

                //Les amendes pour les retards
                //verification si le livre est belle et bien en retard
                var daysLate = (loan.ReturnDate.Value - loan.DueDate).Days;
                if (daysLate > 0)      
                {
                    //get la carte de la DB
                    var libraryCard = await context.LibraryCards.FirstOrDefaultAsync();
                    if (libraryCard == null)
                    {
                        return StatusCode(409, "Aucune library card trouvée");
                    }

                    //calcul du montant de l'amende et ajout dans la DB
                    var fine = (loan.ReturnDate.Value - loan.DueDate).Days * 0.25m;
                    context.Fines.Add(new Models.Fine
                    {
                        LoanId = loan.LoanId,
                        LibraryCardId = libraryCard.LibraryCardId,
                        Amount = fine,
                        IsPaid = false
                    });

                    //ajout de laamende a la balance et desactivation de la carte
                    libraryCard.Balance += fine;
                    libraryCard.IsActive = false;


                }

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

                //sauver
                await context.SaveChangesAsync();


                //javascript pour garder le front end interactif sans avoir a reload la page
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

        //boutton renew qui est dans la liste d'empreunt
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


            //javacript pour garder le front end interactif sans avoir a reload la page
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var daysLeft = (loan.DueDate.Date - DateTime.Today).Days;
                return Json(new { dueDate = loan.DueDate.ToString("MMM dd, yyyy"), daysLeft });
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
