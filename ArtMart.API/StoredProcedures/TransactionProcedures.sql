-- Get artwork transaction details
CREATE PROCEDURE GetArtworkTransaction
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        t.TransactionId,
        t.ArtworkId,
        t.Amount,
        t.Status,
        t.InvoiceNumber,
        t.UpiId,
        t.TransactionDate,
        a.Title AS ArtworkTitle
    FROM Transactions t
    INNER JOIN Artworks a ON t.ArtworkId = a.ArtworkId
    WHERE t.ArtworkId = @ArtworkId
END

-- Get user sales (artist transactions)
CREATE PROCEDURE GetUserSales
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        t.TransactionId,
        t.Amount,
        t.Status,
        t.TransactionDate,
        a.Title AS ArtworkTitle
    FROM Transactions t
    INNER JOIN Artworks a ON t.ArtworkId = a.ArtworkId
    WHERE t.SellerId = @UserId
    ORDER BY t.TransactionDate DESC
END

-- Get user purchases (bidder transactions)
CREATE PROCEDURE GetUserPurchases
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        t.TransactionId,
        t.Amount,
        t.Status,
        t.TransactionDate,
        a.Title AS ArtworkTitle
    FROM Transactions t
    INNER JOIN Artworks a ON t.ArtworkId = a.ArtworkId
    WHERE t.BuyerId = @UserId
    ORDER BY t.TransactionDate DESC
END

-- Get highest bid for artwork
CREATE PROCEDURE GetHighestBid
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT TOP 1 *
    FROM Bids
    WHERE ArtworkId = @ArtworkId
    ORDER BY BidAmount DESC, BidTime DESC
END

-- Get ended auctions needing winner notification
CREATE PROCEDURE GetEndedAuctionsForNotification
AS
BEGIN
    SELECT *
    FROM Artworks
    WHERE Status = 2 -- Ended
    AND WinnerNotified = 0
    AND WinnerId IS NOT NULL
END

-- Mark winner as notified
CREATE PROCEDURE MarkWinnerNotified
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Artworks
    SET WinnerNotified = 1
    WHERE ArtworkId = @ArtworkId
END