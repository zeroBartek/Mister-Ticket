using MisterTicket.Domain.Models;
using QuestPDF.Fluent;

namespace MisterTicket.Application.Interfaces
{
    public interface IPdfService
    {
        Document GeneratePdf(Reservation reservation);
    }
}
