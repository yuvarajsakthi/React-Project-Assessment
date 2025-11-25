-- Stored Procedures for ArtMart Application

-- Get Ended Auctions for Notification
CREATE OR ALTER PROCEDURE GetEndedAuctionsForNotification
AS
BEGIN
    SELECT ArtworkId, Title, CurrentBid, AuctionEndTime, ArtistId, WinnerId, WinnerNotified
    FROM Artworks 
    WHERE AuctionEndTime < GETUTCDATE() 
    AND IsActive = 1 
    AND WinnerNotified = 0
END
GO

-- Mark Winner as Notified
CREATE OR ALTER PROCEDURE MarkWinnerNotified
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Artworks 
    SET WinnerNotified = 1 
    WHERE ArtworkId = @ArtworkId
END
GO

-- Get Highest Bid for Artwork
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

-- Get Artwork with Bids
CREATE OR ALTER PROCEDURE GetArtworkWithBids
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Artworks WHERE ArtworkId = @ArtworkId
END
GO

-- Get Active Artworks
CREATE OR ALTER PROCEDURE GetActiveArtworks
AS
BEGIN
    SELECT * FROM Artworks 
    WHERE IsActive = 1 
    AND AuctionStartTime <= GETUTCDATE() 
    AND AuctionEndTime > GETUTCDATE()
END
GO

-- Get Upcoming Artworks
CREATE OR ALTER PROCEDURE GetUpcomingArtworks
AS
BEGIN
    SELECT * FROM Artworks 
    WHERE AuctionStartTime > GETUTCDATE() 
    AND IsActive = 1
END
GO

-- Get Completed Artworks
CREATE OR ALTER PROCEDURE GetCompletedArtworks
AS
BEGIN
    SELECT * FROM Artworks WHERE IsActive = 0 AND AuctionEndTime < GETUTCDATE()
END
GO

-- Get Artwork Transaction
CREATE OR ALTER PROCEDURE GetArtworkTransaction
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Transactions WHERE ArtworkId = @ArtworkId
END
GO

-- Get User Sales
CREATE OR ALTER PROCEDURE GetUserSales
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Transactions WHERE SellerId = @UserId
END
GO

-- Get User Purchases
CREATE OR ALTER PROCEDURE GetUserPurchases
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Transactions WHERE BuyerId = @UserId
END
GO

-- Get Transaction by Invoice
CREATE OR ALTER PROCEDURE GetTransactionByInvoice
    @InvoiceNumber NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Transactions WHERE InvoiceNumber = @InvoiceNumber
END
GO

-- Get Completed Transactions for Processing
CREATE OR ALTER PROCEDURE GetCompletedTransactions
AS
BEGIN
    SELECT * FROM Transactions 
    WHERE Status = 2 -- Completed
    AND (InvoicePdf IS NULL OR LEN(InvoicePdf) = 0)
END
GO

-- Get Artist Artworks
CREATE OR ALTER PROCEDURE GetArtistArtworks
    @ArtistId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Artworks WHERE ArtistId = @ArtistId
END
GO

-- Mark Auction as Completed
CREATE OR ALTER PROCEDURE MarkAuctionCompleted
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Artworks 
    SET Status = 3 -- Completed
    WHERE ArtworkId = @ArtworkId
END
GO