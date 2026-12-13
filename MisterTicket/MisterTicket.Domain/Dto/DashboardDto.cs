namespace MisterTicket.Domain.Dto
{
    public class DashboardDto
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = "";
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public int ReservedSeats { get; set; }
        public int PaidSeats { get; set; }
        public int Reservations { get; set; }
        public decimal Revenue { get; set; }
        public double FillRate { get; set; }
    }
}
