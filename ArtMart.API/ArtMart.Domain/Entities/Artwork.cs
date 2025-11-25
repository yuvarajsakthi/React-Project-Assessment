using ArtMart.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtMart.Domain.Entities
{
    public class Artwork
    {
        [Key]
        public Guid ArtworkId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public ArtworkCategory Category { get; set; }

        public int BidCount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal StartingPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CurrentBid { get; set; }

        [Required]
        public DateTime AuctionStartTime { get; set; }

        [Required]
        public DateTime AuctionEndTime { get; set; }

        public byte[]? ArtworkImage { get; set; }

        public string? ImageMetadata { get; set; } 

        public byte[]? AdditionalImages { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public AuctionStatus Status { get; set; } = AuctionStatus.Upcoming;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        [Required]
        public Guid ArtistId { get; set; }

        public Guid? WinnerId { get; set; }

        public bool WinnerNotified { get; set; } = false;

        // Navigation Properties
        [ForeignKey("ArtistId")]
        public User Artist { get; set; } = null!;

        [ForeignKey("WinnerId")]
        public User? Winner { get; set; }

        public ICollection<Bid>? Bids { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
    }
}
