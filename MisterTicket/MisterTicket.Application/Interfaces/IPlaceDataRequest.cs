using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IPlaceDataRequest
    {
        Task AddPlace(Place place);
        Task<Place> GetPlace(int id);
        Task<List<Place>> GetAllPlaces();
        Task UpdatePlace(Place place);
        Task DeletePlace(int id);
        Task<List<Zone>> GetZonesFromPlace(int placeId);
        Task AddZone(Zone zone);
        Task DeleteZone(int id);
        Task<Zone?> GetZone(int id);
    }
}
