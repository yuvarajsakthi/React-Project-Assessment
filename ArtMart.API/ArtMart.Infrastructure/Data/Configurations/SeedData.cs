using ArtMart.Domain.Entities;
using ArtMart.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ArtMart.Infrastructure.Data.Configurations
{
    public static class SeedData
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            // Define consistent GUIDs and Dates
            var artistId = new Guid("11111111-1111-1111-1111-111111111111");
            var bidderId = new Guid("22222222-2222-2222-2222-222222222222");
            var artworkId = new Guid("33333333-3333-3333-3333-333333333333");
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = artistId,
                    FirstName = "John",
                    LastName = "Artist",
                    GalleryName = "John's Gallery",
                    Email = "john@artmart.com",
                    PasswordHash = "hashedpassword123",
                    PhoneNumber = "1234567890",
                    Role = UserRole.Artist,
                    CreatedAt = seedDate
                },
                new User
                {
                    UserId = bidderId,
                    FirstName = "Jane",
                    LastName = "Bidder",
                    Email = "jane@artmart.com",
                    PasswordHash = "hashedpassword456",
                    PhoneNumber = "0987654321",
                    Role = UserRole.Bidder,
                    CreatedAt = seedDate
                }
            );

            // Seed Artworks
            modelBuilder.Entity<Artwork>().HasData(
                new Artwork
                {
                    ArtworkId = artworkId,
                    Title = "Abstract Masterpiece",
                    Description = "A beautiful abstract painting",
                    Category = ArtworkCategory.Painting, // Ensure this enum value is correct
                    StartingPrice = 1000.00m,
                    BidCount = 0,
                    AuctionStartTime = seedDate,
                    AuctionEndTime = seedDate.AddDays(7),
                    IsActive = true,
                    CreatedAt = seedDate,
                    ArtistId = artistId
                }
            );
        }
    }
}