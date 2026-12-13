using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IEventDataRequest
    {
        Task AddEvent(Event eevent);
        Task<Event?> GetEvent(int id);
        Task<List<Event>> SearchEvents(string? name, DateTime? date);
        Task<List<Event>> GetAllEvents();
        Task UpdateEvent(Event eevent);
        Task DeleteEvent(int id);
        Task<List<Event>> GetAllEventsForDashboard();
        Task SetInactiveEvent(int id);

    }
}
