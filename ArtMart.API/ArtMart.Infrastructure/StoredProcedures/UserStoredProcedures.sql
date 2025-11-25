-- User-related stored procedures

-- Get all artists
CREATE OR ALTER PROCEDURE sp_GetAllArtists
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserId,
        FirstName,
        LastName,
        GalleryName,
        Email,
        PasswordHash,
        PhoneNumber,
        UpiId,
        UserImage,
        Role,
        CreatedAt
    FROM Users 
    WHERE Role = 'Artist'; -- Role is stored as string
END
GO