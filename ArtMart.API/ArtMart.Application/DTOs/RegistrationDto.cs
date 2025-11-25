using ArtMart.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArtMart.Application.DTOs
{
    public class ArtistRegistrationDto
    {
        [Required]
        public string FirstName { get; set; } = null!;
        
        [Required]
        public string LastName { get; set; } = null!;
        
        [Required]
        public string GalleryName { get; set; } = null!;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
        
        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = null!;
        
        [Phone]
        public string? PhoneNumber { get; set; }
        
        public string? OtpCode { get; set; }
    }

    public class BidderRegistrationDto
    {
        [Required]
        public string FirstName { get; set; } = null!;
        
        [Required]
        public string LastName { get; set; } = null!;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
        
        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = null!;
        
        [Phone]
        public string? PhoneNumber { get; set; }
        
        public string? OtpCode { get; set; }
    }

    public class RegistrationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public UserDto? User { get; set; }
        public List<string>? Errors { get; set; }
    }
}