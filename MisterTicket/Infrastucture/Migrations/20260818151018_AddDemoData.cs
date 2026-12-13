using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "Name", "PlaceId" },
                values: new object[] { 2, new DateTime(2026, 10, 5, 20, 30, 0, 0, DateTimeKind.Unspecified), "Concert Imagine Dragons", "Imagine Dragons", 1 });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "Capacity", "Name" },
                values: new object[,]
                {
                    { 2, 500, "Stade Roi Baudouin" },
                    { 3, 300, "ING Arena" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "Name", "PlaceId" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 10, 15, 20, 45, 0, 0, DateTimeKind.Unspecified), "Match de football", "Belgique vs France", 2 },
                    { 4, new DateTime(2026, 11, 10, 20, 45, 0, 0, DateTimeKind.Unspecified), "Match international", "Belgique vs Espagne", 2 },
                    { 5, new DateTime(2026, 11, 20, 19, 30, 0, 0, DateTimeKind.Unspecified), "Match de basketball", "NBA Exhibition Brussels", 3 },
                    { 6, new DateTime(2026, 12, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), "Spectacle humoristique", "Comedy Night Brussels", 3 }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "Color", "PlaceId", "Price", "Type" },
                values: new object[,]
                {
                    { 3, "gold", 2, 150m, 2 },
                    { 4, "green", 2, 75m, 0 },
                    { 5, "orange", 3, 120m, 2 },
                    { 6, "purple", 3, 60m, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
