using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;

namespace Infrastructure.DataRequest
{
    public class EventSeatDataRequest : IEventSeatDataRequest
    {

        private readonly AppDbContext _context;
        public EventSeatDataRequest(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddEventSeats(List<EventSeat> eventSeats)
        {
            foreach (var eventSeat in eventSeats)
            {
                _context.EventSeats.Add(eventSeat);
            }

            await _context.SaveChangesAsync();
        }

        //lors du chargement de l'event
        public async Task<List<EventSeat>> GetEventSeats(int eventId)
        {
            return await _context.EventSeats.Where(es => es.EventId == eventId).ToListAsync();
        }

        //lors de la copie des place
        public async Task<List<EventSeat>> GetAllEventSeats()
        {
            return await _context.EventSeats.ToListAsync();
        }

        public async Task<bool> CheckEventSeats(int eventId)
        {
            var seats = await _context.EventSeats.Where(s => s.EventId == eventId).ToListAsync();
            return seats.Count > 0;
        }

        public async Task<List<EventSeat>> GetEventSeatsByIds(List<int> ids)
        {
            return await _context.EventSeats.Where(e => ids.Contains(e.Id)).ToListAsync();
        }
    }
}
