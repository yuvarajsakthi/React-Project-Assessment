using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtMart.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPaymentConfirmedField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaymentConfirmed",
                table: "Transactions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPaymentConfirmed",
                table: "Transactions");
        }
    }
}
