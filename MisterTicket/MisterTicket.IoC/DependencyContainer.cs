using Infrastructure.DataRequest;
using Microsoft.Extensions.DependencyInjection;
using MisterTicket.Application.Interfaces;
using MisterTicket.Application.Services;


namespace MisterTicket.IoC
{
    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            // Dependances du projet pour éviter d'instancier manuellement les classes.
            // AddScoped crée une instance par requête HTTP.
            // évite Singleton avec le DbContext pour ne pas partager la même instance de base de données entre plusieurs requêtes. (eviter bug)
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IEventDataRequest, EventDataRequest>();
            services.AddScoped<IPlaceDataRequest, PlaceDataRequest>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserDataRequest, UserDataRequest>();
            services.AddScoped<ISeatDataRequest, SeatDataRequest>();
            services.AddScoped<IEventSeatDataRequest, EventSeatDataRequest>();
            services.AddScoped<IReservationDataRequest, ReservationDataRequest>();
            services.AddScoped<IQRCodeService, QRCodeService>();
            services.AddScoped<IPdfService, PdfService>();
        }
    }
}
