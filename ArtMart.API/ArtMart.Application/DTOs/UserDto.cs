using ArtMart.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace ArtMart.Application.DTOs
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? GalleryName { get; set; }
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? UpiId { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ProfileImage { get; set; }
        public string FullName => $"{FirstName} {LastName}".Trim();
        public bool IsArtist => Role == UserRole.Artist;
        public bool IsBidder => Role == UserRole.Bidder;
    }

    public class CreateUserDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? GalleryName { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public UserRole Role { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public UserDto User { get; set; } = null!;
    }

    public class RefreshTokenDto
    {
        public string RefreshToken { get; set; } = null!;
    }

    public class TokenResponseDto
    {
        public string Token { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }

    public class UpdateUserDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? GalleryName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UpiId { get; set; }
    }

    public class UpdateArtistProfileDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? GalleryName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UpiId { get; set; }
        public IFormFile? ProfileImage { get; set; }
    }

    public class UpdateBidderProfileDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? UpiId { get; set; }
        public IFormFile? ProfileImage { get; set; }
    }
}