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
            if (libraryCard == null || libraryCard.IsActive == false)
            {
               throw new Exception("Library card not found");
            }

            //verifier nbr de livre deja emprunté et le solde de la carte
            var nbrActiveLoans = await context.Loans.CountAsync(l => l.Status == Models.Loan.LoanStatus.Active);
            if(nbrActiveLoans >= 10 && libraryCard.Balance != 0m)
            {
                return StatusCode(409, "You can only borrow 10 books at the same time :(");
            }


            var book = await context.Books.FindAsync(id);
            if (book != null && book.Status == Models.Book.BookStatus.Available)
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
                    
                return RedirectToAction("Index", "Books");
            }
            else
            {
                return NotFound();
            }
            
        }

        public async Task<IActionResult> ReturnBook(int id)
        {
            var loan = await context.Loans.FindAsync(id);
            if (loan != null && loan.Status == Models.Loan.LoanStatus.Active)
            {
                loan.Status = Models.Loan.LoanStatus.Returned;
                loan.ReturnDate = DateTime.Now;
                var book = await context.Books.FindAsync(loan.BookId);
                if (book != null)
                {
                    book.Status = Models.Book.BookStatus.Available;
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
    }
}
