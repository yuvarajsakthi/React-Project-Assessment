using ArtMart.Domain.Enums;
using ArtMart.Application.Helpers;

namespace ArtMart.Application.DTOs
{
    public class ArtworkDto
    {
        public Guid ArtworkId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ArtworkCategory Category { get; set; }
        public int BidCount { get; set; }
        public decimal StartingPrice { get; set; }
        public decimal? CurrentBid { get; set; }
        public DateTime AuctionStartTime { get; set; }
        public DateTime AuctionEndTime { get; set; }
        public string AuctionStartTimeFormatted => IndianFormatHelper.FormatDateTime(AuctionStartTime);
        public string AuctionEndTimeFormatted => IndianFormatHelper.FormatDateTime(AuctionEndTime);
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid ArtistId { get; set; }
        public string ArtistName { get; set; } = null!;
        public string? GalleryName { get; set; }
        public Guid? WinnerId { get; set; }
        public string? WinnerName { get; set; }
        public bool WinnerNotified { get; set; }
        public string? ArtworkImage { get; set; }
        public string? ImageMetadata { get; set; }
        public string? AdditionalImages { get; set; }
        public bool IsExpired => DateTimeHelper.UtcNow > AuctionEndTime;
        public TimeSpan TimeRemaining => AuctionEndTime > DateTimeHelper.UtcNow ? AuctionEndTime - DateTimeHelper.UtcNow : TimeSpan.Zero;
        public AuctionStatus Status { get; set; }
    }

    public class CreateArtworkDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ArtworkCategory Category { get; set; }
        public decimal StartingPrice { get; set; }
        public DateTime AuctionStartTime { get; set; }
        public DateTime AuctionEndTime { get; set; }
    }

    public class UpdateArtworkDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ArtworkCategory Category { get; set; }
        public decimal StartingPrice { get; set; }
        public DateTime AuctionStartTime { get; set; }
        public DateTime AuctionEndTime { get; set; }
    }

    public class ArtworkDetailsDto : ArtworkDto
    {
        public List<BidDto> Bids { get; set; } = new();
        public BidDto? HighestBid { get; set; }
    }
}