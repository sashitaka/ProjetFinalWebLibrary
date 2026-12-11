using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetFinalDevWebLibrary.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int LibraryCardId { get; set; }
        public LibraryCard? LibraryCard { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}
