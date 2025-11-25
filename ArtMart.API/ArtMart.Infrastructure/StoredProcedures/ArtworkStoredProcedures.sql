-- Artwork Related Stored Procedures

CREATE OR ALTER PROCEDURE GetEndedAuctionsForNotification
AS
BEGIN
    SELECT *
    FROM Artworks 
    WHERE AuctionEndTime < GETUTCDATE() 
    AND IsActive = 1 
    AND WinnerNotified = 0
END
GO

CREATE OR ALTER PROCEDURE MarkWinnerNotified
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Artworks 
    SET WinnerNotified = 1 
    WHERE ArtworkId = @ArtworkId
END
GO

CREATE OR ALTER PROCEDURE GetActiveArtworks
AS
BEGIN
    SELECT * FROM Artworks 
    WHERE AuctionStartTime <= GETUTCDATE() 
    AND AuctionEndTime > GETUTCDATE() 
    AND IsActive = 1
END
GO

CREATE OR ALTER PROCEDURE GetUpcomingArtworks
AS
BEGIN
    SELECT * FROM Artworks 
    WHERE AuctionStartTime > GETUTCDATE() 
    AND IsActive = 1
END
GO

CREATE OR ALTER PROCEDURE GetCompletedArtworks
AS
BEGIN
    SELECT * FROM Artworks 
    WHERE Status IN (2, 3)
END
GO

CREATE OR ALTER PROCEDURE GetArtworkWithBids
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Artworks WHERE ArtworkId = @ArtworkId
END
GO

CREATE OR ALTER PROCEDURE GetArtistArtworks
    @ArtistId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Artworks WHERE ArtistId = @ArtistId
END
GO

CREATE OR ALTER PROCEDURE MarkAuctionCompleted
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Artworks 
    SET Status = 3  -- AuctionStatus.Completed
    WHERE ArtworkId = @ArtworkId 
    AND Status = 2  -- Only update if currently Ended
END
GO