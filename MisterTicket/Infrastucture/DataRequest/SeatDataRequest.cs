using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;

namespace Infrastructure.DataRequest
{
    public class SeatDataRequest : ISeatDataRequest
    {
        private readonly AppDbContext _context;
        public SeatDataRequest(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddSeats(List<Seat> seats)
        {
            foreach (var seat in seats)
            {
                _context.Seats.Add(seat);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> CheckSeats(int placeId)
        {
            return await _context.Seats.AnyAsync(s => s.PlaceId == placeId);
        }

        public async Task<List<Seat>> GetSeatsFromPlace(int placeId)
        {
            return await _context.Seats.Include(s => s.Zone).Where(s => s.PlaceId == placeId).ToListAsync();
        }
        public async Task DeleteSeatsFromPlace(int placeId)
        {
            var seats = await _context.Seats.Where(s => s.PlaceId == placeId).ToListAsync();

            foreach (var seat in seats)
            {
                _context.Seats.Remove(seat);
            }

            await _context.SaveChangesAsync();
        }
    }
}
