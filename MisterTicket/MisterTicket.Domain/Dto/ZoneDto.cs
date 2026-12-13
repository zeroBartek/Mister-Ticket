namespace MisterTicket.Domain.Dto
{
    public class ZoneDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Color { get; set; } = "";
        public int Rows { get; set; }
        public int SeatsPerRow { get; set; }
        public int PlaceId { get; set; }
    }
}
