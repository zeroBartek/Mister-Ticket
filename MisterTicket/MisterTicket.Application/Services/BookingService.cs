using Microsoft.Extensions.Logging;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Dto;
using MisterTicket.Domain.Enums;
using MisterTicket.Domain.Models;


namespace MisterTicket.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IEventDataRequest _eventDataRequest;
        private readonly IPlaceDataRequest _placeDataRequest;
        private readonly ISeatDataRequest _seatDataRequest;
        private readonly IEventSeatDataRequest _eventSeatDataRequest;
        private readonly IReservationDataRequest _reservationDataRequest;
        private const int ReservationDurationInMinutes = 2;

        public BookingService(IEventDataRequest eventDataRequest, IPlaceDataRequest placeDataRequest, ISeatDataRequest seatDataRequest, IEventSeatDataRequest eventSeatDataRequest, IReservationDataRequest reservationDataRequest)
        {
            _eventDataRequest = eventDataRequest;
            _placeDataRequest = placeDataRequest;
            _seatDataRequest = seatDataRequest;
            _eventSeatDataRequest = eventSeatDataRequest;
            _reservationDataRequest = reservationDataRequest;
        }

        public async Task AddEvent(Event eevent)
        {
            await _eventDataRequest.AddEvent(eevent);
            await GenerateEventSeats(eevent.Id);

        }

        public async Task AddPlace(Place place)
        {
            await _placeDataRequest.AddPlace(place);
        }

        public async Task DeleteEvent(int id)
        {
            await _eventDataRequest.DeleteEvent(id);
        }

        public async Task DeletePlace(int id)
        {
            await _placeDataRequest.DeletePlace(id);
        }

        public async Task<List<Event>> GetAllEvents()
        {
            return await _eventDataRequest.GetAllEvents();
        }

        public async Task<List<Place>> GetAllPlaces()
        {
            return await _placeDataRequest.GetAllPlaces();
        }

        public async Task<Event?> GetEvent(int id)
        {
            return await _eventDataRequest.GetEvent(id);
        }

        public async Task<Place?> GetPlace(int id)
        {
            return await _placeDataRequest.GetPlace(id);
        }

        public async Task<List<Event>> SearchEvents(string? name, DateTime? date)
        {
            return await _eventDataRequest.SearchEvents(name, date);
        }

        public async Task UpdateEvent(Event eevent)
        {
            await _eventDataRequest.UpdateEvent(eevent);
        }

        public async Task UpdatePlace(Place place)
        {
            await _placeDataRequest.UpdatePlace(place);
        }

        public async Task GenerateSeats(int placeId)
        {
            var place = await _placeDataRequest.GetPlace(placeId);

            if (place == null)
            {
                return;
            }

            bool seatsExist = await _seatDataRequest.CheckSeats(placeId);

            if (seatsExist)
            {
                return;
            }

            var zones = await _placeDataRequest.GetZonesFromPlace(placeId);

            var seats = new List<Seat>();

            int rowNumber = 1;

            foreach (var zone in zones)
            {
                for (int row = 0; row < zone.Rows; row++)
                {
                    for (int number = 1; number <= zone.SeatsPerRow; number++)
                    {
                        var seat = new Seat();
                        seat.Row = rowNumber.ToString();
                        seat.Number = number;
                        seat.PlaceId = placeId;
                        seat.ZoneId = zone.Id;

                        seats.Add(seat);
                    }
                    rowNumber++;
                }
            }
            await _seatDataRequest.AddSeats(seats);
        }

        public async Task<List<Seat>> GetSeats(int placeId)
        {
            return await _seatDataRequest.GetSeatsFromPlace(placeId);
        }

        public async Task GenerateEventSeats(int eventId)
        {
            var eevent = await _eventDataRequest.GetEvent(eventId);

            if (eevent == null)
            {
                return;
            }

            bool eventSeatsExist = await _eventSeatDataRequest.CheckEventSeats(eventId);

            if (eventSeatsExist)
            {
                return;
            }

            var seats = await _seatDataRequest.GetSeatsFromPlace(eevent.PlaceId);

            var eventSeats = new List<EventSeat>();

            foreach (var seat in seats)
            {
                var eventSeat = new EventSeat();

                eventSeat.EventId = eventId;
                eventSeat.Row = seat.Row;
                eventSeat.Number = seat.Number;
                eventSeat.ZoneName = seat.Zone.Name;
                eventSeat.ZoneColor = seat.Zone.Color;
                eventSeat.Price = seat.Zone.Price;
                eventSeat.Status = SeatStatus.Available;

                eventSeats.Add(eventSeat);
            }

            await _eventSeatDataRequest.AddEventSeats(eventSeats);
        }

        public async Task<List<EventSeat>> GetEventSeats(int eventId)
        {
            await CancelExpiredReservations();
            return await _eventSeatDataRequest.GetEventSeats(eventId);
        }

        public async Task<int?> BookSeat(int userId, int eventId, List<int> eventSeatIds)
        {
            await CancelExpiredReservations();
            var eevent = await _eventDataRequest.GetEvent(eventId);

            if (eevent == null)
            {
                return null;
            }

            if (eevent.IsActive == false)
            {
                return null;
            }

            var seats = await _eventSeatDataRequest.GetEventSeatsByIds(eventSeatIds);

            if (seats.Count == 0)
            {
                return null;
            }

            foreach (var seat in seats)
            {
                if (seat.Status != SeatStatus.Available)
                {
                    return null;
                }
                if (seat.EventId != eventId)
                {
                    return null;
                }
            }
            var reservation = new Reservation();
            reservation.UserId = userId;
            reservation.EventId = eventId;
            reservation.Status = ReservationStatus.Pending;
            reservation.CreatedAt = DateTime.UtcNow;
            reservation.ExpiresAt = DateTime.UtcNow.AddMinutes(ReservationDurationInMinutes);
            reservation.EventSeats = seats;

            for (int i = 0; i < seats.Count; i++)
            {
                EventSeat eventSeat = seats[i];
                eventSeat.Status = SeatStatus.Reserved;
                eventSeat.ReservedUntil = reservation.ExpiresAt;
            }

            await _reservationDataRequest.AddReservation(reservation);          
            return reservation.Id;
        }

        public async Task<bool> CancelReservation(int reservationId, int userId)
        {
            var reserv = await _reservationDataRequest.GetReservation(reservationId);

            if (reserv == null)
                return false;

            if (reserv.UserId != userId)
                return false;

            if (reserv.Status != ReservationStatus.Pending)
                return false;

            reserv.Status = ReservationStatus.Cancelled;

            foreach (var seat in reserv.EventSeats)
            {
                seat.Status = SeatStatus.Available;
                seat.ReservedUntil = null;
            }

            await _reservationDataRequest.SaveChanges();
            return true;
        }

        public async Task<bool> CancelExpiredReservations()
        {
            var reservations = await _reservationDataRequest.GetExpiredReservations();

            if (reservations.Count == 0)
            {
                return false;
            }

            foreach (var reservation in reservations)
            {
                reservation.Status = ReservationStatus.Cancelled;
                foreach (var eventSeat in reservation.EventSeats)
                {
                    eventSeat.Status = SeatStatus.Available;
                    eventSeat.ReservedUntil = null;
                }
            }
            await _reservationDataRequest.SaveChanges();
            return true;
        }

        public async Task<bool> Pay(int reservationId, int userId)
        {
            var reservation = await _reservationDataRequest.GetReservationForPayment(reservationId);

            if (reservation == null)
                return false;

            if (reservation.UserId != userId)
                return false;

            if (reservation.Status != ReservationStatus.Pending)
                return false;

            if (reservation.ExpiresAt < DateTime.UtcNow)
                return false;

            decimal totalPrice = 0;

            foreach (var eventSeat in reservation.EventSeats)
            {
                totalPrice += eventSeat.Price;
            }

            var payment = new Payment();
            payment.Reference = Guid.NewGuid().ToString();
            payment.Amount = totalPrice;
            payment.Status = PaymentStatus.Success;
            payment.ReservationId = reservation.Id;
            reservation.Payment = payment;
            reservation.Status = ReservationStatus.Paid;

            foreach (var eventSeat in reservation.EventSeats)
            {
                eventSeat.Status = SeatStatus.Paid;
                eventSeat.ReservedUntil = null;
            }

            await _reservationDataRequest.SaveChanges();
            return true;
        }

        public async Task<List<Reservation>> GetHistoryReservations(int userId)
        {
            var reservations = await _reservationDataRequest.GetReservationForUser(userId);
            return reservations;
        }

        public async Task<Reservation?> GetTicket(int reservationId, int userId)
        {
            var reservation = await _reservationDataRequest.GetReservationTicket(reservationId);

            if (reservation == null)
                return null;

            if (reservation.UserId != userId)
                return null;

            if (reservation.Status != ReservationStatus.Paid)
                return null;

            return reservation;
        }

        public async Task<DashboardDto?> GetDashboard(int eventId)
        {
            var eevent = await _eventDataRequest.GetEvent(eventId);

            if (eevent == null)
            {
                return null;
            }

            var seats = await _eventSeatDataRequest.GetEventSeats(eventId);

            var reservations = await _reservationDataRequest.GetAllReservations();

            var eventReservations = reservations.Where(r => r.EventId == eventId).ToList();

            int availableSeats = 0;
            int reservedSeats = 0;
            int paidSeats = 0;

            foreach (var seat in seats)
            {
                if (seat.Status == SeatStatus.Available)
                {
                    availableSeats++;
                }

                if (seat.Status == SeatStatus.Reserved)
                {
                    reservedSeats++;
                }

                if (seat.Status == SeatStatus.Paid)
                {
                    paidSeats++;
                }
            }

            decimal revenue = 0;

            foreach (var reservation in eventReservations)
            {
                if (reservation.Payment != null &&
                    reservation.Payment.Status == PaymentStatus.Success)
                {
                    revenue += reservation.Payment.Amount;
                }
            }

            int occupiedSeats = reservedSeats + paidSeats;

            double fillRate = 0;

            if (seats.Count > 0)
            {
                fillRate = (double)occupiedSeats / seats.Count * 100;
            }

            var dashboard = new DashboardDto
            {
                EventId = eevent.Id,
                EventName = eevent.Name,

                TotalSeats = seats.Count,
                AvailableSeats = availableSeats,
                ReservedSeats = reservedSeats,
                PaidSeats = paidSeats,

                Reservations = eventReservations.Count,

                Revenue = revenue,
                FillRate = Math.Round(fillRate, 2)
            };

            return dashboard;
        }
        public async Task<List<Zone>> GetZones(int placeId)
        {
            return await _placeDataRequest.GetZonesFromPlace(placeId);
        }
        public async Task AddZone(Zone zone)
        {
            await _placeDataRequest.AddZone(zone);
            await _seatDataRequest.DeleteSeatsFromPlace(zone.PlaceId);
            await GenerateSeats(zone.PlaceId);
        }
        public async Task DeleteZone(int id)
        {
            var zone = await _placeDataRequest.GetZone(id);

            if (zone == null)
            {
                return;
            }

            int placeId = zone.PlaceId;

            await _seatDataRequest.DeleteSeatsFromPlace(placeId);

            await _placeDataRequest.DeleteZone(id);

            await GenerateSeats(placeId);
        }

        public async Task<bool> CheckZoneCapacity(int placeId, int capacity)
        {
            var place = await _placeDataRequest.GetPlace(placeId);

            if (place == null)
            {
                return false;
            }

            var zones = await _placeDataRequest.GetZonesFromPlace(placeId);

            int totalCapacity = 0;

            foreach (var zone in zones)
            {
                totalCapacity += zone.Capacity;
            }

            totalCapacity += capacity;

            if (totalCapacity > place.Capacity)
            {
                return false;
            }

            return true;
        }

        public async Task<List<Event>> GetAllEventsForDashboard()
        {
            return await _eventDataRequest.GetAllEventsForDashboard();
        }

        public async Task SetInactiveEvent(int id)
        {
            await _eventDataRequest.SetInactiveEvent(id);
        }

        public async Task<Reservation?> GetReservation(int id)
        {
            return await _reservationDataRequest.GetReservation(id);
        }
    }
}
