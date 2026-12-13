using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "Capacity", "Name" },
                values: new object[] { 1, 100, "Forest National" });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "Name", "PlaceId" },
                values: new object[] { 1, new DateTime(2026, 9, 20, 20, 0, 0, 0, DateTimeKind.Unspecified), "Concert", "TomorrowLand", 1 });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "Color", "PlaceId", "Price", "Type" },
                values: new object[,]
                {
                    { 1, "gold", 1, 100m, 2 },
                    { 2, "blue", 1, 50m, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
