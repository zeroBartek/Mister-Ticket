using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IQRCodeService
    {
        string GenerateQRCodeDataUri(string content, int pixelsPerModule = 20);
        string GenerateTicketPayload(Reservation reservation);
    }
}
