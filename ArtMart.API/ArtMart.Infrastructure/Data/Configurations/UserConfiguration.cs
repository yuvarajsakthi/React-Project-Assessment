using ArtMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtMart.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            // Primary Key
            entity.HasKey(u => u.UserId);

            // Indexes and Constraints
            entity.HasIndex(u => u.Email).IsUnique();

            // Properties
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(u => u.GalleryName).HasMaxLength(100);
            entity.Property(u => u.PhoneNumber).HasMaxLength(15);

            // Enum conversion (Storing enum value as a string in the database)
            entity.Property(u => u.Role).HasConversion<string>().IsRequired();

            // Computed Property (Not mapped to a database column)
            entity.Ignore(u => u.FullName);
            entity.Ignore(u => u.IsArtist);
            entity.Ignore(u => u.IsBidder);

            entity.Property(u => u.CreatedAt).IsRequired();

            // Relationships (Navigation properties)
            // User can be a Buyer in many transactions
            entity.HasMany(u => u.ArtworksBought)
                  .WithOne(t => t.Buyer)
                  .HasForeignKey(t => t.BuyerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // User can be a Seller in many transactions
            entity.HasMany(u => u.ArtworksSold)
                  .WithOne(t => t.Seller)
                  .HasForeignKey(t => t.SellerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // User can place many bids
            entity.HasMany(u => u.BidsPlaced)
                  .WithOne(b => b.Bidder)
                  .HasForeignKey(b => b.BidderId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}