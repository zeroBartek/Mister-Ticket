using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string Reference { get; set; } = "";
        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;
        public Payment()
        {
        }
    }
}
