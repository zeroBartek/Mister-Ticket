namespace MisterTicket.Domain.Models
{
    public class Place
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Capacity { get; set; }

        public List<Event> Events { get; set; } = new();

        public List<Zone> Zones { get; set; } = new();

        public List<Seat> Seats { get; set; } = new();
    }
}
