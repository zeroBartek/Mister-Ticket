using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;
using QRCoder;

namespace MisterTicket.Application.Services
{
    public class QRCodeService : IQRCodeService
    {
        public string GenerateQRCodeDataUri(string content, int pixelsPerModule = 20)
        {
            //objet de la librairie
            using var qrGenerator = new QRCodeGenerator();
            
            //utilise objet pour transformer le texte (content) en data qr code
            using var qrCodeData = qrGenerator.CreateQrCode(content,QRCodeGenerator.ECCLevel.Q);

            var pngQr = new PngByteQRCode(qrCodeData);
            byte[] pngBytes = pngQr.GetGraphic(pixelsPerModule);

            //image en Base64 pour l'envoyer au frontend
            return $"data:image/png;base64,{Convert.ToBase64String(pngBytes)}";
        }

        public string GenerateTicketPayload(Reservation reservation)
        {
            //contenu du qr code
            return $"Reservation:{reservation.Id};" +
                   $"User:{reservation.UserId};" +
                   $"Event:{reservation.EventId};";
        }
    }
}
