using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashDrop.InventoryService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockItems",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalStock = table.Column<int>(type: "int", nullable: false),
                    Reserved = table.Column<int>(type: "int", nullable: false),
                    // This is the actual mechanism that stops overselling under
                    // concurrent load: SQL Server auto-increments this on every
                    // UPDATE, and EF Core includes "WHERE RowVersion = @original"
                    // in its UPDATE statement - a second writer whose RowVersion
                    // no longer matches gets 0 rows affected, which EF Core
                    // surfaces as DbUpdateConcurrencyException.
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockItems", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Confirmed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                });

            // Backs GetExpiredReservationsAsync's WHERE !Confirmed AND ExpiresAtUtc <= @now,
            // which the timer-triggered Function runs every minute - needs to stay fast
            // as reservation volume grows during a drop.
            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Confirmed_ExpiresAtUtc",
                table: "Reservations",
                columns: new[] { "Confirmed", "ExpiresAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Reservations");
            migrationBuilder.DropTable(name: "StockItems");
        }
    }
}
