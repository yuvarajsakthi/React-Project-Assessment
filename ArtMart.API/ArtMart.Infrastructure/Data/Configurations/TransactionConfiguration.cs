using ArtMart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtMart.Infrastructure.Data.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> entity)
        {
            // Primary Key
            entity.HasKey(t => t.TransactionId);

            // Indexes
            entity.HasIndex(t => t.InvoiceNumber).IsUnique(); // Invoice numbers must be unique
            entity.HasIndex(t => t.PaymentOrderId).IsUnique(false);

            // Properties
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(t => t.TransactionDate).IsRequired();
            entity.Property(t => t.Status).HasConversion<string>().IsRequired();
            entity.Property(t => t.PaymentMethod).HasConversion<string>();

            entity.Property(t => t.InvoiceNumber).IsRequired().HasMaxLength(50);
            entity.Property(t => t.TransactionReference).HasMaxLength(100);
            entity.Property(t => t.PaymentOrderId).HasMaxLength(100);
            entity.Property(t => t.PdfFilePath).HasMaxLength(255);
            entity.Property(t => t.IsInvoiceSent).HasDefaultValue(false);

            // Relationships

            // 1. Artwork Relationship
            entity.HasOne(t => t.Artwork)
                  .WithMany(a => a.Transactions)
                  .HasForeignKey(t => t.ArtworkId)
                  .OnDelete(DeleteBehavior.Restrict);

            // 2. Buyer Relationship
            entity.HasOne(t => t.Buyer)
                  .WithMany(u => u.ArtworksBought)
                  .HasForeignKey(t => t.BuyerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // 3. Seller Relationship
            entity.HasOne(t => t.Seller)
                  .WithMany(u => u.ArtworksSold)
                  .HasForeignKey(t => t.SellerId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}