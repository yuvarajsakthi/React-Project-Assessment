-- Bid Related Stored Procedures

CREATE OR ALTER PROCEDURE GetHighestBid
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT TOP 1 * 
    FROM Bids 
    WHERE ArtworkId = @ArtworkId 
    ORDER BY BidAmount DESC
END
GO