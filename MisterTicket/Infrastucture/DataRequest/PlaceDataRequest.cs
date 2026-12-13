using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;

namespace Infrastructure.DataRequest 
{
    public class PlaceDataRequest : IPlaceDataRequest
    {
        private readonly AppDbContext _context;
        public PlaceDataRequest(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddPlace(Place place)
        {
            _context.Places.Add(place);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePlace(int id)
        {
            var place = await _context.Places.FindAsync(id);

            if (place != null)
            {
                _context.Places.Remove(place);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Place>> GetAllPlaces()
        {
            return await _context.Places.ToListAsync();
        }

        public async Task<Place> GetPlace(int id)
        {
            var place = await _context.Places.FindAsync(id);

            if (place != null)
            {
                return place;
            }
            return null;

        }

        public async Task<List<Zone>> GetZonesFromPlace(int placeId)
        {
            return await _context.Zones.Where(z => z.PlaceId == placeId).ToListAsync();
        }

        public async Task UpdatePlace(Place place)
        {
            _context.Places.Update(place);
            await _context.SaveChangesAsync();
        }

        public async Task AddZone(Zone zone)
        {
            _context.Zones.Add(zone);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteZone(int id)
        {
            var zone = await _context.Zones.FindAsync(id);

            if (zone != null)
            {
                _context.Zones.Remove(zone);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Zone?> GetZone(int id)
        {
            return await _context.Zones.FindAsync(id);
        }
    }
}
