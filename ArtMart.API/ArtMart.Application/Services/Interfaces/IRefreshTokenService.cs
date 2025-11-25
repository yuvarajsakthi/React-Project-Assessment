namespace ArtMart.Application.Services.Interfaces
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken(Guid userId);
        void StoreRefreshToken(Guid userId, string refreshToken);
        bool ValidateRefreshToken(Guid userId, string refreshToken);
        void RevokeRefreshToken(Guid userId);
    }
}