using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IEventSeatDataRequest
    {
        Task AddEventSeats(List<EventSeat> eventSeats);
        Task<List<EventSeat>> GetEventSeats(int eventId);
        Task<bool> CheckEventSeats(int eventId);
        Task<List<EventSeat>> GetEventSeatsByIds(List<int> ids);
        Task<List<EventSeat>> GetAllEventSeats();
    }
}
