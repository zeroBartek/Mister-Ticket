using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;

namespace Infrastructure.DataRequest
{
    public class EventDataRequest : IEventDataRequest
    {
        private readonly AppDbContext _context;
        public EventDataRequest(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddEvent(Event eevent)
        {
            _context.Events.Add(eevent);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEvent(int id)
        {
            var eevent = await _context.Events.FindAsync(id);

            if (eevent != null)
            {
                _context.Events.Remove(eevent);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SetInactiveEvent(int id)
        {
            var eevent = await _context.Events.FindAsync(id);

            if (eevent == null)
            {
                return;
            }
            eevent.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<Event>> GetAllEvents()
        {
            return await _context.Events.Include(e => e.Place).Where(e => e.IsActive == true).ToListAsync();
        }

        public async Task<Event?> GetEvent(int id)
        {
            var eevent = await _context.Events.Include(e => e.Place).FirstOrDefaultAsync(e => e.Id == id);
            return eevent;
        }

        public async Task<List<Event>> SearchEvents(string? name, DateTime? date)
        {
            if (!string.IsNullOrEmpty(name) && date.HasValue)
            {
                return await _context.Events.Where(e => e.Name.Contains(name) && e.Date.Date == date.Value.Date).Where(e => e.IsActive == true).ToListAsync();
            }

            else if (!string.IsNullOrEmpty(name))
            {
                return await _context.Events.Where(e => e.Name.Contains(name)).Where(e => e.IsActive == true).ToListAsync();
            }

            else if (date.HasValue)
            {
                return await _context.Events.Where(e => e.Date.Date == date.Value.Date).Where(e => e.IsActive == true).ToListAsync();
            }

            else
            {
                return await _context.Events.ToListAsync();
            }
        }

        public async Task UpdateEvent(Event eevent)
        {
            _context.Events.Update(eevent);
            await _context.SaveChangesAsync();
        }


        public async Task<List<Event>> GetAllEventsForDashboard()
        {
            return await _context.Events.Include(e => e.Place).ToListAsync();
        }
    }
}
