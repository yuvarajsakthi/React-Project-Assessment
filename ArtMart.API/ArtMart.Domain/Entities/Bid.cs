using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtMart.Domain.Entities
{
    public class Bid
    {
        [Key]
        public Guid BidId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BidAmount { get; set; }

        [Required]
        public DateTime BidTime { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsWinningBid { get; set; } = false;

        // Foreign Keys
        [Required]
        public Guid ArtworkId { get; set; }

        [Required]
        public Guid BidderId { get; set; }

        // Navigation Properties
        [ForeignKey("ArtworkId")]
        public Artwork Artwork { get; set; } = null!;

        [ForeignKey("BidderId")]
        public User Bidder { get; set; } = null!;
    }
}
