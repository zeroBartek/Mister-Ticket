using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public ReservationStatus Status { get; set; }  = ReservationStatus.Pending;

        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public DateTime? ExpiresAt { get; set; }

        public Payment? Payment { get; set; }

        public List<EventSeat> EventSeats { get; set; } = new();

    }
}
