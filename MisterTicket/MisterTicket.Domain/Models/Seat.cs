namespace MisterTicket.Domain.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public string Row { get; set; } = "";
        public int Number { get; set; }

        public int PlaceId { get; set; }
        public Place Place { get; set; } = null!;

        public int ZoneId { get; set; }
        public Zone Zone { get; set; } = null!;
    }
}

