using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtMart.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetEndedAuctionsForNotification
                AS
                BEGIN
                    SELECT ArtworkId, Title, CurrentBid, AuctionEndTime, ArtistId, WinnerId, WinnerNotified
                    FROM Artworks 
                    WHERE AuctionEndTime < GETUTCDATE() 
                    AND IsActive = 1 
                    AND WinnerNotified = 0
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE MarkWinnerNotified
                    @ArtworkId UNIQUEIDENTIFIER
                AS
                BEGIN
                    UPDATE Artworks 
                    SET WinnerNotified = 1 
                    WHERE ArtworkId = @ArtworkId
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetHighestBid
                    @ArtworkId UNIQUEIDENTIFIER
                AS
                BEGIN
                    SELECT TOP 1 * 
                    FROM Bids 
                    WHERE ArtworkId = @ArtworkId 
                    ORDER BY BidAmount DESC
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetActiveArtworks
                AS
                BEGIN
                    SELECT * FROM Artworks WHERE IsActive = 1
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetCompletedTransactions
                AS
                BEGIN
                    SELECT * FROM Transactions 
                    WHERE Status = 2
                    AND (InvoicePdf IS NULL OR LEN(InvoicePdf) = 0)
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetArtistArtworks
                    @ArtistId UNIQUEIDENTIFIER
                AS
                BEGIN
                    SELECT * FROM Artworks WHERE ArtistId = @ArtistId
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetEndedAuctionsForNotification");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS MarkWinnerNotified");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetHighestBid");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetActiveArtworks");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetCompletedTransactions");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetArtistArtworks");
        }
    }
}
