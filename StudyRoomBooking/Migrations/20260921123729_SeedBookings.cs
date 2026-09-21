using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudyRoomBooking.Migrations
{
    /// <inheritdoc />
    public partial class SeedBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CreatedBy", "EndTime", "RoomId", "StartTime", "Subject", "Topic" },
                values: new object[,]
                {
                    { 1, "Student 1", new DateTime(2026, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "ITPE3200", "MVC and Entity Framework" },
                    { 2, "Student 2", new DateTime(2026, 10, 2, 16, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 10, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), "DATA2410", "Exam preparation" },
                    { 3, "Student 3", new DateTime(2026, 10, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 10, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), "ITPE3200", "Group project work" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
