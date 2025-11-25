using Microsoft.AspNetCore.Http;

namespace ArtMart.Application.Validators
{
    public static class ImageValidator
    {
        private static readonly string[] AllowedFormats = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
        private const long MinFileSize = 1024; // 1KB

        public static (bool IsValid, string ErrorMessage) ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return (false, "Image is required");

            if (file.Length < MinFileSize)
                return (false, "Image file is too small (minimum 1KB)");

            if (file.Length > MaxFileSize)
                return (false, "Image file is too large (maximum 5MB)");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedFormats.Contains(extension))
                return (false, $"Invalid image format. Allowed formats: {string.Join(", ", AllowedFormats)}");

            if (!IsValidImageMimeType(file.ContentType))
                return (false, "Invalid file type. Only image files are allowed");

            return (true, string.Empty);
        }

        private static bool IsValidImageMimeType(string contentType)
        {
            var allowedMimeTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp", "image/bmp" };
            return allowedMimeTypes.Contains(contentType.ToLowerInvariant());
        }

        public static async Task<byte[]> ConvertToByteArrayAsync(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }
    }
}