using ArtMart.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtMart.Domain.Entities
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string LastName { get; set; } = null!;

        [StringLength(100)]
        public string? GalleryName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = null!;

        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(50)]
        public string? UpiId { get; set; }

        public byte[]? UserImage { get; set; }

        [Required]
        public UserRole Role { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Transaction> ArtworksBought { get; set; } = new List<Transaction>();
        
        public virtual ICollection<Transaction> ArtworksSold { get; set; } = new List<Transaction>();
        
        public virtual ICollection<Bid> BidsPlaced { get; set; } = new List<Bid>();
        
        public virtual ICollection<Artwork> CreatedArtworks { get; set; } = new List<Artwork>();

        // Computed properties
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        [NotMapped]
        public bool IsArtist => Role == UserRole.Artist;

        [NotMapped]
        public bool IsBidder => Role == UserRole.Bidder;


    }
}