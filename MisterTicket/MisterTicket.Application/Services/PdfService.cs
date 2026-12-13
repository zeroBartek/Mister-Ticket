using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MisterTicket.Application.Services
{
    public class PdfService : IPdfService
    {
        private Reservation _reservation = null!;

        [Obsolete]
        public Document GeneratePdf(Reservation reservation)
        {
            _reservation = reservation;

            //creer pdf
            return Document.Create(container =>
            {
                //creer la page
                container.Page(page =>
                {
                    page.PageColor(Colors.White);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontColor(Colors.Black).FontSize(10));
                    
                    //appel methode pour le contenu et le header
                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                });
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem()
                    .Text("MisterTicket")
                    .FontSize(25)
                    .Bold();

                row.RelativeItem().Column(column =>
                {
                    column.Item()
                        .AlignRight()
                        .Text("Client ID: " + _reservation.User.Id);

                    column.Item()
                        .AlignRight()
                        .Text("Client Name: " + _reservation.User.Name);
                });
            });
        }

        [Obsolete]
        private void ComposeContent(IContainer container)
        {
            container.PaddingTop(40).Row(row =>
            {
                // Partie gauche avec les informations de la réservation avec largeur de 100
                row.ConstantItem(100).Column(column =>
                {
                    column.Item().Text("Ticket").Bold().FontSize(15);
                    column.Item().PaddingTop(10).Text("Reservation Number");
                    column.Item().Text(_reservation.Id.ToString()).Bold();
                    column.Item().PaddingTop(10).Text("Date Of Issue");
                    column.Item().Text(_reservation.CreatedAt.ToString("dd/MM/yyyy")).Bold();
                });

                // Partie droite avec le tableau avec la place restante
                row.RelativeItem().Column(column =>
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(def =>
                        {
                            //largeur des colonnes du tableau
                            def.ConstantColumn(155);
                            def.ConstantColumn(90);
                            def.ConstantColumn(80);
                            def.ConstantColumn(100);
                        });

                        //style titre du tableau
                        static IContainer HeaderCellStyle(IContainer container) =>
                            container.Background(Colors.Grey.Darken3).Padding(8).DefaultTextStyle(x => x.FontColor(Colors.White));

                        //style donnees du tableau
                        static IContainer ItemCellStyle(IContainer container) =>
                            container.Padding(8);

                        //titres du tableau
                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCellStyle).Text("Description");
                            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Seat Row");
                            header.Cell().Element(HeaderCellStyle).AlignCenter().Text("Seat Number");
                            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Amount");
                        });

                    //donnees du tableau 1 siege = 1 ligne
                    foreach (var eventSeat in _reservation.EventSeats)
                    {
                        table.Cell().Element(ItemCellStyle).Text(_reservation.Event.Name+ ", " + _reservation.Event.Date.ToString("dd/MM/yyyy")).Bold();
                            table.Cell().Element(ItemCellStyle).AlignRight().Text(eventSeat.Row);
                            table.Cell().Element(ItemCellStyle).AlignCenter().Text(eventSeat.Number);
                            table.Cell().Element(ItemCellStyle).AlignRight().Text(eventSeat.Price.ToString() + " €");
                            // Ligne de séparation
                            table.Cell().ColumnSpan(4).BorderBottom(0.3f);
                        }
                    });

                    column.Item().PaddingTop(20).Text("Subtotal");

                    if (_reservation.Payment != null)
                    {
                        column.Item().Text(_reservation.Payment.Amount.ToString() + " €");
                        column.Item().PaddingTop(10).Text("Total").Bold();
                        column.Item().Text(_reservation.Payment.Amount.ToString() + " €").Bold();
                    }
                });
            });
        }
    }

}