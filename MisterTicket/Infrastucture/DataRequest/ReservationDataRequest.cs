using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Enums;
using MisterTicket.Domain.Models;


namespace Infrastructure.DataRequest
{
    public class ReservationDataRequest : IReservationDataRequest
    {
        private readonly AppDbContext _context;
        public ReservationDataRequest(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
        }
        public async Task<Reservation?> GetReservation(int id)
        {
            var res = await _context.Reservations.Include(r => r.Event).Include(r => r.EventSeats).FirstOrDefaultAsync(r => r.Id == id);
            return res;
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Reservation>> GetExpiredReservations()
        {
            return await _context.Reservations.Include(r => r.EventSeats).Where(r => r.Status == ReservationStatus.Pending && r.ExpiresAt < DateTime.UtcNow).ToListAsync();
        }

        public async Task<Reservation?> GetReservationForPayment(int reservationId)
        {
            var reservation = await _context.Reservations.Include(r => r.EventSeats).Include(r => r.Payment).FirstOrDefaultAsync(r => r.Id == reservationId);
            return reservation;
        }

        public async Task<List<Reservation>> GetReservationForUser(int userId)
        {
            return await _context.Reservations.Include(r => r.Event).Include(r => r.EventSeats).Include(r => r.Payment).Where(r => r.UserId == userId).ToListAsync();
        }

        public async Task<Reservation?> GetReservationTicket(int reservationId)
        {
            var reservation = await _context.Reservations.Include(r => r.User).Include(r => r.Event).ThenInclude(e => e.Place).Include(r => r.EventSeats).Include(r => r.Payment).FirstOrDefaultAsync(r => r.Id == reservationId);

            return reservation;
        }

        public async Task<List<Reservation>> GetAllReservations()
        {
            return await _context.Reservations.Include(r => r.EventSeats).Include(r => r.Event).ThenInclude(e => e.Place).Include(r => r.Payment).ToListAsync();
        }


    }
}
