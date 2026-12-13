using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MisterTicket.Api.Hubs;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Dto;
using MisterTicket.Domain.Models;
using QuestPDF.Fluent;
using System.Security.Claims;

namespace MisterTicket.Api.Controllers
{
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IQRCodeService _qrCodeService;
        private readonly IPdfService _pdfService;
        private readonly IHubContext<SeatHub> _hubContext;

        public BookingController(IBookingService bookingService, IQRCodeService qrCodeService, IPdfService pdfService, IHubContext<SeatHub> hubContext)
        {
            _bookingService = bookingService;
            _qrCodeService = qrCodeService;
            _pdfService = pdfService;
            _hubContext = hubContext;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchEvents(string? name, DateTime? date)
        {
            var events = await _bookingService.SearchEvents(name, date);
            return Ok(events);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPost("event/add")]
        public async Task<IActionResult> AddEvent(EventDto request)
        {
            var eevent = new Event
            {
                Name = request.Name,
                Date = request.Date,
                Description = request.Description,
                PlaceId = request.PlaceId
            };

            await _bookingService.AddEvent(eevent);
            await _hubContext.Clients.All.SendAsync("DashboardUpdated");
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpDelete("event/delete/{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            await _bookingService.DeleteEvent(id);
            await _hubContext.Clients.All.SendAsync("DashboardUpdated");
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPut("event/update")]
        public async Task<IActionResult> UpdateEvent(EventDto request)
        {
            var eevent = new Event
            {
                Id = request.Id,
                Name = request.Name,
                Date = request.Date,
                Description = request.Description,
                PlaceId = request.PlaceId
            };

            await _bookingService.UpdateEvent(eevent);
            return Ok();
        }

        [HttpGet("events")]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _bookingService.GetAllEvents();
            return Ok(events);
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("event/{id}")]
        public async Task<IActionResult> GetEvent(int id)
        {
            var eevent = await _bookingService.GetEvent(id);

            if (eevent == null)
            {
                return null;
            }

            return Ok(eevent);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpGet("places")]
        public async Task<IActionResult> GetAllPlaces()
        {
            var places = await _bookingService.GetAllPlaces();
            return Ok(places);
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("place/{id}")]
        public async Task<IActionResult> GetPlace(int id)
        {
            var place = await _bookingService.GetPlace(id);

            if (place == null)
            {
                return null;
            }

            return Ok(place);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("place/add")]
        public async Task<IActionResult> AddPlace(PlaceDto request)
        {
            var place = new Place
            {
                Name = request.Name,
                Capacity = request.Capacity,
            };

            await _bookingService.AddPlace(place);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("place/update")]
        public async Task<IActionResult> UpdatePlace(PlaceDto request)
        {
            var place = new Place
            {
                Id= request.Id,
                Name = request.Name,
                Capacity = request.Capacity,
            };

            await _bookingService.UpdatePlace(place);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("place/delete/{id}")]
        public async Task<IActionResult> DeletePlace(int id)
        {
            await _bookingService.DeletePlace(id);
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPost("place/{placeId}/generate-seats")]
        public async Task<IActionResult> GenerateSeats(int placeId)
        {
            await _bookingService.GenerateSeats(placeId);
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("place/{placeId}/seats")]
        public async Task<IActionResult> GetSeats(int placeId)
        {
            var seats = await _bookingService.GetSeats(placeId);

            var result = seats.Select(seat => new
            {
                seat.Id,
                seat.Row,
                seat.Number,
                Zone = seat.Zone.Name,
                ZoneColor = seat.Zone.Color,
                Price = seat.Zone.Price
            });

            return Ok(result);
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("event/{eventId}/seats")]
        public async Task<IActionResult> GetEventSeats(int eventId)
        {
            bool expired = await _bookingService.CancelExpiredReservations();

            if (expired)
            {
                await _hubContext.Clients.All.SendAsync("SeatsUpdated");
                await _hubContext.Clients.All.SendAsync("GlobalNotification","A reserved seat has just become available!");
                await _hubContext.Clients.All.SendAsync("DashboardUpdated");
            }
            var eventSeats = await _bookingService.GetEventSeats(eventId);
            var result = eventSeats.Select(eventSeat => new
            {
                EventSeatId = eventSeat.Id,
                Row = eventSeat.Row,
                Number = eventSeat.Number,
                Zone = eventSeat.ZoneName,
                ZoneColor = eventSeat.ZoneColor,
                Price = eventSeat.Price,
                Status = eventSeat.Status.ToString(),
                ReservedUntil = eventSeat.ReservedUntil
            });

            return Ok(result);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPost("event/{eventId}/generate-event-seats")]
        public async Task<IActionResult> GenerateEventSeats(int eventId)
        {
            await _bookingService.GenerateEventSeats(eventId);
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpPost("booking")]
        public async Task<IActionResult> BookSeat(ReservationDto request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return null;

            int userId = int.Parse(userIdClaim);
            var result = await _bookingService.BookSeat(userId, request.EventId, request.EventSeatIds);

            if (result == null)
                return BadRequest("Seat not available");

            await _hubContext.Clients.All.SendAsync("SeatsUpdated");
            await _hubContext.Clients.User(userId.ToString()).SendAsync("ConfirmationMessage", "Reservation confirmed!");
            await _hubContext.Clients.All.SendAsync("DashboardUpdated");

            return Ok(new
            {
                reservationId = result
            });
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpPost("reservation/{reservationId}/cancel")]
        public async Task<IActionResult> CancelBooking(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return null;

            int userId = int.Parse(userIdClaim);
            bool result = await _bookingService.CancelReservation(reservationId, userId);

            if (result == false)
                return BadRequest("not canceled");

            var reservation = await _bookingService.GetReservation(reservationId);
            string eventName = reservation.Event.Name;

            await _hubContext.Clients.All.SendAsync("SeatsUpdated");
            await _hubContext.Clients.All.SendAsync("DashboardUpdated");
            await _hubContext.Clients.All.SendAsync("GlobalNotification", "A reserved seat has just become available at " + eventName + " !");

            return Ok("canceled");
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpPost("reservation/{reservationId}/pay")]
        public async Task<IActionResult> PayBooking(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
            {
                return null;
            }

            int userId = int.Parse(userIdClaim);
            bool result = await _bookingService.Pay(reservationId, userId);

            if (result == false)
                return BadRequest("Payment refused");

            await _hubContext.Clients.All.SendAsync("SeatsUpdated");
            await _hubContext.Clients.All.SendAsync("DashboardUpdated");

            return Ok("Payment accepted");
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("reservations/history")]
        public async Task<IActionResult> GetHistoryReservations()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return null;

            int userId = int.Parse(userIdClaim);
            var reservations = await _bookingService.GetHistoryReservations(userId);

            var result = new List<object>();

            foreach (var reservation in reservations)
            {
                var seats = new List<object>();

                foreach (var eventSeat in reservation.EventSeats)
                {
                    seats.Add(new
                    {
                        Row = eventSeat.Row,
                        Number = eventSeat.Number
                    });
                }

                decimal paymentAmount = 0;

                if (reservation.Payment != null)
                {
                    paymentAmount = reservation.Payment.Amount;
                }

                result.Add(new
                {
                    Id = reservation.Id,
                    Event = reservation.Event.Name,
                    EventDate = reservation.Event.Date,
                    Status = reservation.Status.ToString(),
                    CreatedAt = reservation.CreatedAt,
                    ExpiresAt = reservation.ExpiresAt,
                    Seats = seats,
                    PaymentAmount = paymentAmount
                });
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("reservation/{reservationId}/qr")]
        public async Task<IActionResult> GetQRCodeForReservation(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return null;

            int userId = int.Parse(userIdClaim);
            var reservation = await _bookingService.GetTicket(reservationId, userId);

            if (reservation == null)
                return BadRequest("Ticket not available");

            string content = _qrCodeService.GenerateTicketPayload(reservation);
            string qrCode = _qrCodeService.GenerateQRCodeDataUri(content);

            return Ok(qrCode);
        }

        [Authorize(Roles = "Admin,Organizer,Client")]
        [HttpGet("reservation/{reservationId}/ticket")]
        public async Task<IActionResult> GetTicketPDFForReservation(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return null;

            int userId = int.Parse(userIdClaim);
            var reservation = await _bookingService.GetTicket(reservationId, userId);

            if (reservation == null)
                return BadRequest("Ticket not available");

            var content = _pdfService.GeneratePdf(reservation);
            byte[] pdf = content.GeneratePdf();

            return File(pdf,"application/pdf","Ticket-" + reservation.Id + ".pdf");
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpGet("dashboard/{eventId}")]
        public async Task<IActionResult> GetDashboard(int eventId)
        {
            var dashboard = await _bookingService.GetDashboard(eventId);

            if (dashboard == null)
            {
                return null;
            }

            return Ok(dashboard);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpGet("place/{placeId}/zones")]
        public async Task<IActionResult> GetZones(int placeId)
        {
            var zones = await _bookingService.GetZones(placeId);
            return Ok(zones);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPost("zone/add")]
        public async Task<IActionResult> AddZone(ZoneDto request)
        {
            int capacity = request.Rows * request.SeatsPerRow;
            bool valid = await _bookingService.CheckZoneCapacity( request.PlaceId,capacity);

            if (valid == false)
            {
                return BadRequest("Place capacity exceeded");
            }

            var zone = new Zone
            {
                Name = request.Name,
                Price = request.Price,
                Rows = request.Rows,
                Color = request.Color,
                SeatsPerRow = request.SeatsPerRow,
                Capacity = capacity,
                PlaceId = request.PlaceId
            };

            await _bookingService.AddZone(zone);
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpDelete("zone/delete/{id}")]
        public async Task<IActionResult> DeleteZone(int id)
        {
            await _bookingService.DeleteZone(id);
            return Ok();
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpGet("dashboard/events")]
        public async Task<IActionResult> GetAllEventsForDashboard()
        {
            var events = await _bookingService.GetAllEventsForDashboard();
            return Ok(events);
        }

        [Authorize(Roles = "Admin,Organizer")]
        [HttpPut("event/inactive/{id}")]
        public async Task<IActionResult> SetInactiveEvent(int id)
        {
            await _bookingService.SetInactiveEvent(id);

            return Ok();
        }
    }


}

