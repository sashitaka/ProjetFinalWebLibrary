using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetFinalDevWebLibrary.Models;

namespace ProjetFinalDevWebLibrary.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<LibraryCard> LibraryCards { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Fine>()
                .HasOne(f => f.LibraryCard)
                .WithMany(c => c.Fines)
                .OnDelete(DeleteBehavior.Restrict);

            //quand on lance l'app pour la premiere fois ca va creer la seule et unique library card
            builder.Entity<LibraryCard>().HasData(new LibraryCard
            {
                LibraryCardId = 1,
                Balance = 0m,
                IsActive = true
            });
        }
    }
}
