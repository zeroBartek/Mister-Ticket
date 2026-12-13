namespace MisterTicket.Domain.Dto
{
    public class ReservationDto
    {
        public int EventId { get; set; }
        public List<int> EventSeatIds { get; set; } = new();
    }
}
