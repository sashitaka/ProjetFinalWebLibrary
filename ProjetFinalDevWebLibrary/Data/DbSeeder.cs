using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Models;

namespace ProjetFinalDevWebLibrary.Data
{
    public static class DbSeeder
    {
        // Appelee au demarrage: cree la base, applique les migrations
        // et ajoute les donnees de depart seulement si les tables sont vides.
        public static void Initialize(AppDbContext db)
        {
            db.Database.Migrate();

            // une seule carte de bibliotheque pour tout le site
            if (!db.LibraryCards.Any())
            {
                db.LibraryCards.Add(new LibraryCard { Balance = 0m, IsActive = true });
            }

            // quelques livres pour que le catalogue ne soit pas vide
            if (!db.Books.Any())
            {
                db.Books.AddRange(
                    new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", Category = "Fantasy", Price = 19.99m, Status = Book.BookStatus.Available },
                    new Book { Title = "The Fellowship of the Ring", Author = "J.R.R. Tolkien", Category = "Fantasy", Price = 24.99m, Status = Book.BookStatus.Available },
                    new Book { Title = "Dune", Author = "Frank Herbert", Category = "Science Fiction", Price = 24.50m, Status = Book.BookStatus.Available },
                    new Book { Title = "Foundation", Author = "Isaac Asimov", Category = "Science Fiction", Price = 17.95m, Status = Book.BookStatus.Available },
                    new Book { Title = "1984", Author = "George Orwell", Category = "Dystopian", Price = 14.99m, Status = Book.BookStatus.Available },
                    new Book { Title = "Brave New World", Author = "Aldous Huxley", Category = "Dystopian", Price = 15.50m, Status = Book.BookStatus.Available },
                    new Book { Title = "Pride and Prejudice", Author = "Jane Austen", Category = "Classic", Price = 12.99m, Status = Book.BookStatus.Available },
                    new Book { Title = "Frankenstein", Author = "Mary Shelley", Category = "Classic", Price = 11.99m, Status = Book.BookStatus.Available },
                    new Book { Title = "Murder on the Orient Express", Author = "Agatha Christie", Category = "Mystery", Price = 13.75m, Status = Book.BookStatus.Available },
                    new Book { Title = "The Da Vinci Code", Author = "Dan Brown", Category = "Thriller", Price = 16.25m, Status = Book.BookStatus.Available },
                    new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Category = "History", Price = 22.00m, Status = Book.BookStatus.Available },
                    new Book { Title = "Clean Code", Author = "Robert C. Martin", Category = "Programming", Price = 39.99m, Status = Book.BookStatus.Available }
                );
            }

            db.SaveChanges();
        }
    }
}
