using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetFinalDevWebLibrary.Models
{
    public class Fine
    {
        public int FineId { get; set; }

        public int LoanId { get; set; }

        public Loan? Loan { get; set; }


        public int LibraryCardId { get; set; }

        public LibraryCard? LibraryCard { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public bool IsPaid { get; set; }
    }
}
