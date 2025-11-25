using ArtMart.Application.Helpers;
using Xunit;

namespace ArtMart.Tests
{
    public class ValidationHelperTests
    {
        [Fact]
        public void IsValidEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            var email = "test@gmail.com";

            // Act
            var result = ValidationHelper.IsValidEmail(email);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsValidEmail_InvalidEmail_ReturnsFalse()
        {
            // Arrange
            var email = "invalid-email";

            // Act
            var result = ValidationHelper.IsValidEmail(email);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsValidAmount_ValidAmount_ReturnsTrue()
        {
            // Arrange
            var amount = 100.50m;

            // Act
            var result = ValidationHelper.IsValidAmount(amount);

            // Assert
            Assert.True(result);
        }


    }
}