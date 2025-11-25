using ArtMart.Application.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace ArtMart.Application.Services.Implementations
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;

        public RefreshTokenService(IMemoryCache cache, IConfiguration configuration)
        {
            _cache = cache;
            _configuration = configuration;
        }



        public string GenerateRefreshToken(Guid userId)
        {
            var userIdBytes = userId.ToByteArray();
            var randomBytes = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            
            var tokenBytes = new byte[32];
            Array.Copy(userIdBytes, 0, tokenBytes, 0, 16);
            Array.Copy(randomBytes, 0, tokenBytes, 16, 16);
            
            return Convert.ToBase64String(tokenBytes);
        }

        public void StoreRefreshToken(Guid userId, string refreshToken)
        {
            var expiryDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpiryInDays"]!);
            var expiry = DateTime.UtcNow.AddDays(expiryDays);
            
            _cache.Set($"refresh_token_{userId}", refreshToken, expiry);
        }

        public bool ValidateRefreshToken(Guid userId, string refreshToken)
        {
            var storedToken = _cache.Get<string>($"refresh_token_{userId}");
            return storedToken != null && storedToken == refreshToken;
        }

        public void RevokeRefreshToken(Guid userId)
        {
            _cache.Remove($"refresh_token_{userId}");
        }
    }
}