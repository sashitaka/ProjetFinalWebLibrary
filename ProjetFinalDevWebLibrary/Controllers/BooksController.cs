using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Data;
using ProjetFinalDevWebLibrary.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ProjetFinalDevWebLibrary.Controllers
{
    public class BooksController(AppDbContext context) : Controller
    {

        //action principale qui montre la liste des livres dans la DB
        public async Task<IActionResult> Index(string? search)
        {
            //pour rechercher on get le book avec asqueryable
            var query = context.Books.AsNoTracking().AsQueryable();

            //on s'assure que l'entree n'est pas vide ensuite on fait une query
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(b => b.Title.Contains(search));
            }

            //puis on retourne la liste recu venant du query
            ViewData["Search"] = search;
            var allBooks = await query.ToListAsync();
            return View(allBooks);
        }

        //page pour ajouter un nouveau livre
        public async Task<IActionResult> Create()
        {
            return View(new Book()); 
        }


        //action pour ajouter un nouveau livre grace au formulaire
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,Category,Price")] Book book)
        {
            if (ModelState.IsValid)
            {
                //on trim les entree pour eviter les erreurs a cause des espaces
                book.Title = book.Title.Trim();
                book.Author = book.Author.Trim();
                book.Category = book.Category.Trim();
                //arondit le prix du livre a 2 decimales pour pas avoir un prix absurd
                book.Price = Math.Round(book.Price, 2);
                book.Status = Book.BookStatus.Available;

                //ajoute le livre dans DB et sauve
                context.Books.Add(book);
                await context.SaveChangesAsync();

                //message temporaire pour confirmer le livre est ajoute
                TempData["Success"] = $"{book.Title} was added to the catalog.";

                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        //bouton pour delete un livre dans la liste de livre
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            //get le livre avec son ID dans la DB
            var book = await context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            //check si le livre est emprunter ou reserver sinon on ne delete pas
            if(book.Status == Book.BookStatus.Borrowed || book.Status == Book.BookStatus.Reserved)
            {
                TempData["Error"] = $"{book.Title} is currently borrowed or reserved and cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            //supprime le livre de la DB et sauve les changements
            context.Books.Remove(book);
            await context.SaveChangesAsync();

            //javascript pour garder le front end interactif sans avoir a reload la page
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Ok();

            return RedirectToAction(nameof(Index));
        }
    }
}
