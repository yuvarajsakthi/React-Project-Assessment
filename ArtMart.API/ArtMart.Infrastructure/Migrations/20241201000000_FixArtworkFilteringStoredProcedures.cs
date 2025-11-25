using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtMart.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixArtworkFilteringStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE GetUpcomingArtworks
                AS
                BEGIN
                    SELECT * FROM Artworks 
                    WHERE AuctionStartTime > GETUTCDATE() 
                    AND IsActive = 1
                END
            ");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE GetActiveArtworks
                AS
                BEGIN
                    SELECT * FROM Artworks 
                    WHERE AuctionStartTime <= GETUTCDATE() 
                    AND AuctionEndTime > GETUTCDATE() 
                    AND IsActive = 1
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE GetUpcomingArtworks
                AS
                BEGIN
                    SELECT * FROM Artworks 
                    WHERE Status = 0
                END
            ");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE GetActiveArtworks
                AS
                BEGIN
                    SELECT * FROM Artworks 
                    WHERE Status = 1
                END
            ");
        }
    }
}