using Moq;
using AuthApp.Application.Services;
using AuthApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using AuthApp.Domain.Entities;
using AuthApp.Application.Interfaces;

namespace AuthAppTest.Unit.Application.Services
{
    public class AuthServiceUnitTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IJwtService> _jwtServiceMock;
        private readonly Mock<ILogger<AuthService>> _loggerMock;
        private readonly AuthService _authService;

        public AuthServiceUnitTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _loggerMock = new Mock<ILogger<AuthService>>();
            _jwtServiceMock = new Mock<IJwtService>();
            _authService = new AuthService(_userRepositoryMock.Object, _loggerMock.Object, _jwtServiceMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnSuccess_WhenCredentialsAreValid()
        {
            var username = "testuser";
            var password = "testuser";
            var user = new User(username, password);
            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync(username))
                .ReturnsAsync(user);

            var result = await _authService.LoginAsync(username, password);

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);
        }

       

        [Fact]
        public async Task LoginAsync_ShouldReturnError_WhenPasswordIsInvalidOrUserNotFound()
        {
            var username = "unknown";
            var password = "wrongpass";
            var user = new User("testuser", "password123");
            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync(username))
                .ReturnsAsync(user);

            var result = await _authService.LoginAsync(username, password);

            Assert.False(result.Success);
            Assert.Equal("Wrong username or password", result.ErrorMessage);
          
        }
    }

    
}