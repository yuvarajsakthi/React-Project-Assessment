namespace ArtMart.Application.DTOs
{
    public class ArtworkImageDto
    {
        public int Order { get; set; }
        public bool IsPrimary { get; set; }
        public string? ImageType { get; set; }
        public string ImageUrl { get; set; } = null!; // URL to retrieve the image
    }
}