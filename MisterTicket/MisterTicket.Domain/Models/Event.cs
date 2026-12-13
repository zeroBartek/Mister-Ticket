namespace MisterTicket.Domain.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;

        public int PlaceId { get; set; }
        public Place Place { get; set; } = null!;

        public List<Reservation> Reservations { get; set; } = new();

        public Event()
        {
        }

        public Event(string name, DateTime date, string description) 
        {
            Name = name;
            Date = date;
            Description = description;
        }
    }
}
