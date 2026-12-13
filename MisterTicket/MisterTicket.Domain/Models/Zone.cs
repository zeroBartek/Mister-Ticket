
namespace MisterTicket.Domain.Models
{
    public class Zone
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string Color { get; set; } = "";
        public int Rows { get; set; }
        public int SeatsPerRow { get; set; }

        public int PlaceId { get; set; }
        public Place Place { get; set; } = null!;

        public List<Seat> Seats { get; set; } = new();
    }
}
