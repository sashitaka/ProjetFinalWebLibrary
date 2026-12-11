using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetFinalDevWebLibrary.Models
{
    public class LibraryCard
    {
        public int LibraryCardId { get; set; }

        public string MemberId { get; set; } = string.Empty;
        public ApplicationUser? Member { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Fine> Fines { get; set; } = new List<Fine>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
