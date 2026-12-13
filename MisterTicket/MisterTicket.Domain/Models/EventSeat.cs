using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Models
{
    public class EventSeat
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public SeatStatus Status { get; set; } = SeatStatus.Available;
        public DateTime? ReservedUntil { get; set; }
        public List<Reservation> Reservations { get; set; } = new();

        public string Row { get; set; } = "";
        public int Number { get; set; }
        public string ZoneName { get; set; } = "";
        public string ZoneColor { get; set; } = "";
        public decimal Price { get; set; }
    }
}
