using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelBooking.Api.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    AuthUserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    Nationality = table.Column<string>(type: "TEXT", nullable: true),
                    IcOrPassport = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxAdults = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomNumber = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    RoomTypeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PricePerNight = table.Column<double>(type: "REAL", precision: 10, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Floor = table.Column<int>(type: "INTEGER", nullable: false),
                    Amenities = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    GuestId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CheckInDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    CheckOutDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    TotalPrice = table.Column<double>(type: "REAL", precision: 10, scale: 2, nullable: false),
                    NumberOfGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<uint>(type: "INTEGER", nullable: false, defaultValue: 0u)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "AuthUserId", "CreatedAt", "Email", "FullName", "IcOrPassport", "Nationality", "Phone" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000021"), new Guid("11111111-0000-0000-0000-000000000012"), new DateTime(2026, 6, 18, 8, 20, 50, 255, DateTimeKind.Utc).AddTicks(6585), "staff@email.com", "John Doe", "A12345678", "American", "+1-555-1234" },
                    { new Guid("11111111-0000-0000-0000-000000000022"), new Guid("11111111-0000-0000-0000-000000000011"), new DateTime(2026, 6, 18, 8, 20, 50, 255, DateTimeKind.Utc).AddTicks(6603), "staff2@email.com", "John Admin", "A87654321", "American", "+1-555-5678" }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "MaxAdults", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000001"), 2, "Comfortable room with essential amenities.", 2, "Standard" },
                    { new Guid("11111111-0000-0000-0000-000000000002"), 2, "Spacious room with premium furnishings and city view.", 3, "Deluxe" },
                    { new Guid("11111111-0000-0000-0000-000000000003"), 4, "Luxurious suite with separate living area and panoramic view.", 4, "Suite" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "LastLogin", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000011"), new DateTime(2026, 6, 18, 8, 20, 50, 135, DateTimeKind.Utc).AddTicks(9893), "admin@hotelease.com", true, null, "$2a$11$dETOkmaSu7jrSlGf3Tc4JuOfZXCmuv8iZQWCw9dVAY3iusot8j5WO", "admin", "admin" },
                    { new Guid("11111111-0000-0000-0000-000000000012"), new DateTime(2026, 6, 18, 8, 20, 50, 255, DateTimeKind.Utc).AddTicks(5665), "staff@hotelease.com", true, null, "$2a$11$7zyRtcSz6tixG9IUEwkTcOaK90rNrhl9Q/ztVp4P.jdi0LMcIgeQa", "staff", "staff" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Amenities", "Floor", "PricePerNight", "RoomNumber", "RoomTypeId", "Status" },
                values: new object[,]
                {
                    { new Guid("1f68d363-8f10-448f-9b93-4422acb7b5a4"), "WiFi|Air Conditioning|TV|Mini Bar|Jacuzzi|Panoramic View|Living Room", 3, 880.0, "301", new Guid("11111111-0000-0000-0000-000000000003"), "Available" },
                    { new Guid("55aaa91e-6417-4563-97a8-d3c7b31b512f"), "WiFi|Air Conditioning|TV|Mini Bar|City View", 2, 450.0, "201", new Guid("11111111-0000-0000-0000-000000000002"), "Available" },
                    { new Guid("5b00f980-1293-44a7-a6b2-a2dc7d0b9fed"), "WiFi|Air Conditioning|TV", 1, 280.0, "101", new Guid("11111111-0000-0000-0000-000000000001"), "Available" },
                    { new Guid("b004f624-74d9-431d-b9e5-fd15a2558ee9"), "WiFi|Air Conditioning|TV", 1, 280.0, "102", new Guid("11111111-0000-0000-0000-000000000001"), "Available" },
                    { new Guid("fe600890-6fc8-49c2-a1be-5c33a2c4b0eb"), "WiFi|Air Conditioning|TV|Mini Bar|City View", 2, 450.0, "202", new Guid("11111111-0000-0000-0000-000000000002"), "Available" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Guests_AuthUserId",
                table: "Guests",
                column: "AuthUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_GuestId",
                table: "Reservations",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_RoomId_CheckInDate_CheckOutDate",
                table: "Reservations",
                columns: new[] { "RoomId", "CheckInDate", "CheckOutDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
