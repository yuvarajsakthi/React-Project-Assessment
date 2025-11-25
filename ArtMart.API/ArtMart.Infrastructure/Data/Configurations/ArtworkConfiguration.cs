using ArtMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtMart.Infrastructure.Data.Configurations
{
    public class ArtworkConfiguration : IEntityTypeConfiguration<Artwork>
    {
        public void Configure(EntityTypeBuilder<Artwork> entity)
        {
            // Primary Key
            entity.HasKey(a => a.ArtworkId);

            // Property Configurations
            entity.Property(a => a.Title).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Description).HasMaxLength(500);
            entity.Property(a => a.Category).HasConversion<string>().IsRequired();
            entity.Property(a => a.Status).HasConversion<int>().IsRequired();
            entity.Property(a => a.StartingPrice).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(a => a.CurrentBid).HasColumnType("decimal(18,2)");
            entity.Property(a => a.AuctionStartTime).IsRequired();
            entity.Property(a => a.AuctionEndTime).IsRequired();
            entity.Property(a => a.IsActive).IsRequired();
            entity.Property(a => a.CreatedAt).IsRequired();
            entity.Property(a => a.BidCount).HasDefaultValue(0);

            // Image data can be large, but byte[] is fine if file size is managed.
            entity.Property(a => a.ArtworkImage);

            // Relationships

            // 1. Artist (Seller) Relationship
            entity.HasOne(a => a.Artist)
                  .WithMany() // Assuming Artist doesn't have an ICollection<Artwork> property
                  .HasForeignKey(a => a.ArtistId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of Artist if their artwork exists

            // 2. Winner Relationship
            entity.HasOne(a => a.Winner)
                  .WithMany()
                  .HasForeignKey(a => a.WinnerId)
                  .OnDelete(DeleteBehavior.SetNull) // Set WinnerId to NULL if the User (Winner) is deleted
                  .IsRequired(false);

            // 3. Bids Collection
            entity.HasMany(a => a.Bids)
                  .WithOne(b => b.Artwork)
                  .HasForeignKey(b => b.ArtworkId)
                  .OnDelete(DeleteBehavior.Cascade); // Deleting artwork deletes all associated bids

            // 4. Transactions Collection
            entity.HasMany(a => a.Transactions)
                  .WithOne(t => t.Artwork)
                  .HasForeignKey(t => t.ArtworkId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of artwork if transactions exist
        }
    }
}