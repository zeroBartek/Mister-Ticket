using MisterTicket.Domain.Dto;
using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IBookingService
    {
        Task AddEvent(Event eevent);
        Task<List<Event>> SearchEvents(string? name, DateTime? date);
        Task<Event?> GetEvent(int id);
        Task<List<Event>> GetAllEvents();
        Task DeleteEvent(int id);
        Task UpdateEvent(Event eevent);
        Task<List<Place>> GetAllPlaces();
        Task<Place?> GetPlace(int id);
        Task AddPlace(Place place);
        Task UpdatePlace(Place place);
        Task DeletePlace(int id);
        Task GenerateSeats(int eventId);
        Task<List<Seat>> GetSeats(int eventId);
        Task GenerateEventSeats(int eventId);
        Task<int?> BookSeat(int userId, int eventId, List<int> eventSeatIds);
        Task<List<EventSeat>> GetEventSeats(int eventId);
        Task<bool> CancelReservation(int reservationId, int userId);
        Task<bool> Pay(int reservationId, int userId);
        Task<List<Reservation>> GetHistoryReservations(int userId);
        Task<Reservation?> GetTicket(int reservationId, int userId);
        Task<DashboardDto?> GetDashboard(int eventId);
        Task<List<Zone>> GetZones(int placeId);
        Task AddZone(Zone zone);
        Task DeleteZone(int id);
        Task<bool> CheckZoneCapacity(int placeId, int capacity);
        Task<bool> CancelExpiredReservations();
        Task<List<Event>> GetAllEventsForDashboard();
        Task SetInactiveEvent(int id);
        Task<Reservation?> GetReservation(int id);
    }
}
