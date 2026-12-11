namespace ProjetFinalDevWebLibrary.Models
{
    public class Reservation
    {
        public enum ReservationStatus { Pending, Fulfilled, Cancelled }

        public int ReservationId { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public string MemberId { get; set; } = string.Empty;
        public ApplicationUser? Member { get; set; }

        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    }
}
