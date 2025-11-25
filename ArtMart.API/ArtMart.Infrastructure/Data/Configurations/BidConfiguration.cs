using ArtMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtMart.Infrastructure.Data.Configurations
{
    public class BidConfiguration : IEntityTypeConfiguration<Bid>
    {
        public void Configure(EntityTypeBuilder<Bid> entity)
        {
            // Primary Key
            entity.HasKey(b => b.BidId);

            // Properties
            entity.Property(b => b.BidAmount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(b => b.BidTime).IsRequired();
            entity.Property(b => b.IsWinningBid).HasDefaultValue(false);

            // Relationships

            // 1. Artwork Relationship
            entity.HasOne(b => b.Artwork)
                  .WithMany(a => a.Bids)
                  .HasForeignKey(b => b.ArtworkId)
                  .OnDelete(DeleteBehavior.Cascade); // Consistent with ArtworkConfiguration

            // 2. Bidder Relationship
            entity.HasOne(b => b.Bidder)
                  .WithMany(u => u.BidsPlaced)
                  .HasForeignKey(b => b.BidderId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a User who has placed bids
        }
    }
}