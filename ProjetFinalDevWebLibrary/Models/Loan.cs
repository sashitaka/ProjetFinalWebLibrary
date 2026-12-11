namespace ProjetFinalDevWebLibrary.Models
{
    public class Loan
    {
        public enum LoanStatus { Active, Returned, Overdue }

        public int LoanId { get; set; }

        public int BookId { get; set; }

        public Book? Book { get; set; }

        public string MemberId { get; set; } = string.Empty;

        public ApplicationUser? Member { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public LoanStatus Status { get; set; } = LoanStatus.Active;

        public ICollection<Fine> Fines { get; set; } = new List<Fine>();
    }
}
