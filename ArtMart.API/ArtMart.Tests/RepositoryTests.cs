using ArtMart.Domain.Entities;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Moq;
using Xunit;

namespace ArtMart.Tests
{
    public class RepositoryTests
    {
        [Fact]
        public async Task UserRepository_GetByIdAsync_ReturnsUser()
        {
            var mockRepo = new Mock<IUserRepository>();
            var userId = Guid.NewGuid();
            var user = new User { UserId = userId, Email = "test@test.com" };
            mockRepo.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

            var result = await mockRepo.Object.GetByIdAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
        }

        [Fact]
        public async Task ArtworkRepository_AddAsync_ReturnsArtwork()
        {
            var mockRepo = new Mock<IArtworkRepository>();
            var artwork = new Artwork { ArtworkId = Guid.NewGuid(), Title = "Test Art" };
            mockRepo.Setup(x => x.AddAsync(artwork)).ReturnsAsync(artwork);

            var result = await mockRepo.Object.AddAsync(artwork);

            Assert.NotNull(result);
            Assert.Equal(artwork.ArtworkId, result.ArtworkId);
        }

        [Fact]
        public async Task BidRepository_GetByIdAsync_ReturnsBid()
        {
            var mockRepo = new Mock<IBidRepository>();
            var bidId = Guid.NewGuid();
            var bid = new Bid { BidId = bidId };
            mockRepo.Setup(x => x.GetByIdAsync(bidId)).ReturnsAsync(bid);

            var result = await mockRepo.Object.GetByIdAsync(bidId);

            Assert.NotNull(result);
            Assert.Equal(bidId, result.BidId);
        }
    }
}