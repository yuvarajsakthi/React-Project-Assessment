using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ArtMart.Infrastructure.Data
{
    public class ArtMartDbContext : DbContext
    {
        public ArtMartDbContext(DbContextOptions<ArtMartDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Apply all IEntityTypeConfiguration classes found in this assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // 2. Separate Seed Data Call
            SeedData.Configure(modelBuilder);
        }
    }
}