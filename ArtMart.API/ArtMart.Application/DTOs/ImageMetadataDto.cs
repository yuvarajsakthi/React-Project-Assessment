namespace ArtMart.Application.DTOs
{
    public class ImageMetadataDto
    {
        public int Order { get; set; }
        public bool IsPrimary { get; set; }
        public string Type { get; set; } = null!;
        public int StartByte { get; set; }
        public int Length { get; set; }
    }
}