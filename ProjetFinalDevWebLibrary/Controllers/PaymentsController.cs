using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using ProjetFinalDevWebLibrary.Models;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class PaymentsController(AppDbContext context) : Controller
    {
        //action qui retourne la library card a la page
        public async Task<IActionResult> Index()
        {
            var libraryCard = await context.LibraryCards
                .AsNoTracking()
                .Include(lc => lc.Fines)
                    .ThenInclude(f => f.Loan)
                        .ThenInclude(l => l!.Book)
                .FirstOrDefaultAsync();

            return View(libraryCard);
        }


        //boutton pour payer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int? fineId, decimal? amount)
        {
            //si on recoit un fineID paye le montant precis sinon on recoit le montant choisi a payer

            var card = await context.LibraryCards.FirstOrDefaultAsync();
            if(card == null)
            {
                return Fail("No library card found.");
            }


            if (card.Balance <= 0m)
            { 
                return Fail("You don't owe anything right now.");
            }

            decimal payAmount;

            //si on recoit un fine ID donc on veut payer un montant precis
            if (fineId.HasValue)
            {
                //get le prix de la fine
                var fine = await context.Fines
                    .FirstOrDefaultAsync(f => f.FineId == fineId.Value && !f.IsPaid);

                if (fine == null)
                    return Fail("That fine was not found or is already paid.");

                //on ne paie jamais plus que ce qui est du
                payAmount = Math.Min(fine.Amount, card.Balance);
                fine.IsPaid = true;
            }
            else
            {
                //payer montant libre
                if(amount == null || amount.Value <= 0m)
                    return Fail("Enter an amount greater than 0.");

                //arroundit le montant a 2 decimals
                payAmount = Math.Round(amount.Value, 2);

                //ne pas payer 0
                if (payAmount <= 0m)
                {
                    return Fail("Rentrer un montant plus grand que zero");
                }

                // ne pas payer plus que la balance
                if(payAmount > card.Balance)
                {
                    return Fail($"Vous ne pouvez pas payer plus que votre balance ({card.Balance:C}).");
                }
                   
            }

            //le paiement diminue le montant du
            card.Balance -= payAmount;

            //ajouter a la liste de payements faits
            context.Payments.Add(new Payment
            {
                LibraryCardId = card.LibraryCardId,
                Amount = payAmount,
                PaymentDate = DateTime.Now
            });

            //si la balance est a 0 on reactive la carte tout les amendes sont payes
            if(card.Balance == 0m)
            {
                card.IsActive = true;

                var remainingFines = await context.Fines.Where(f => !f.IsPaid).ToListAsync();
                foreach (var f in remainingFines)
                    f.IsPaid = true;
            }

            await context.SaveChangesAsync();

            //message de succes
            TempData["Success"] = card.Balance == 0m
                ? $"Payment of {payAmount:C} received. You're all settled and your card is active."
                : $"Payment of {payAmount:C} received. You still owe {card.Balance:C}.";

            return RedirectToAction(nameof(Index));
        }

        private IActionResult Fail(string message)
        {
            TempData["Error"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
