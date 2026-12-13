using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEventIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Events",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Events");

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "Capacity", "Name" },
                values: new object[,]
                {
                    { 1, 100, "Forest National" },
                    { 2, 500, "Stade Roi Baudouin" },
                    { 3, 300, "ING Arena" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "Name", "PlaceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 20, 20, 0, 0, 0, DateTimeKind.Unspecified), "Concert", "TomorrowLand", 1 },
                    { 2, new DateTime(2026, 10, 5, 20, 30, 0, 0, DateTimeKind.Unspecified), "Concert Imagine Dragons", "Imagine Dragons", 1 },
                    { 3, new DateTime(2026, 10, 15, 20, 45, 0, 0, DateTimeKind.Unspecified), "Match de football", "Belgique vs France", 2 },
                    { 4, new DateTime(2026, 11, 10, 20, 45, 0, 0, DateTimeKind.Unspecified), "Match international", "Belgique vs Espagne", 2 },
                    { 5, new DateTime(2026, 11, 20, 19, 30, 0, 0, DateTimeKind.Unspecified), "Match de basketball", "NBA Exhibition Brussels", 3 },
                    { 6, new DateTime(2026, 12, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), "Spectacle humoristique", "Comedy Night Brussels", 3 }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "Capacity", "Color", "Name", "PlaceId", "Price", "Rows", "SeatsPerRow" },
                values: new object[,]
                {
                    { 1, 20, "", "VIP", 1, 100m, 0, 0 },
                    { 2, 80, "", "Standard", 1, 50m, 0, 0 }
                });
        }
    }
}
