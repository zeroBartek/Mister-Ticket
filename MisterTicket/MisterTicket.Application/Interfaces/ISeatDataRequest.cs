using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface ISeatDataRequest
    {
        Task AddSeats(List<Seat> seats);
        Task<bool> CheckSeats(int placeId);
        Task<List<Seat>> GetSeatsFromPlace(int placeId);
        Task DeleteSeatsFromPlace(int placeId);

    }
}
