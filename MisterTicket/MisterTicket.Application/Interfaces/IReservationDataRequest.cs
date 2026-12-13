using MisterTicket.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MisterTicket.Application.Interfaces
{
    public interface IReservationDataRequest
    {
        Task AddReservation(Reservation reservation);
        Task<Reservation?> GetReservation(int id);
        Task<List<Reservation>> GetAllReservations();
        Task SaveChanges();
        Task<List<Reservation>> GetExpiredReservations();
        Task<Reservation?> GetReservationForPayment(int reservationId);
        Task<List<Reservation>> GetReservationForUser(int userId);
        Task<Reservation?> GetReservationTicket(int reservationId);

    }
}
