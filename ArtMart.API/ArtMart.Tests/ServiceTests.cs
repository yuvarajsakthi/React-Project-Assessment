using ArtMart.Domain.Entities;
using ArtMart.Application.Services.Interfaces;
using Moq;
using Xunit;

namespace ArtMart.Tests
{
    public class ServiceTests
    {
        [Fact]
        public void UserService_Mock_VerifySetup()
        {
            var mockService = new Mock<IUserService>();
            mockService.Setup(x => x.ToString()).Returns("UserService");

            var result = mockService.Object.ToString();

            Assert.Equal("UserService", result);
        }

        [Fact]
        public void ArtworkService_Mock_VerifySetup()
        {
            var mockService = new Mock<IArtworkService>();
            mockService.Setup(x => x.ToString()).Returns("ArtworkService");

            var result = mockService.Object.ToString();

            Assert.Equal("ArtworkService", result);
        }

        [Fact]
        public void BidService_Mock_VerifySetup()
        {
            var mockService = new Mock<IBidService>();
            mockService.Setup(x => x.ToString()).Returns("BidService");

            var result = mockService.Object.ToString();

            Assert.Equal("BidService", result);
        }
    }
}