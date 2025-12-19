using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using AuthApp.Application.Services;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace AuthAppTest.Unit.Application.Services
{
    public class ProfileServiceUnitTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<ILogger<ProfileService>> _loggerMock;
        private readonly ProfileService _profileService;

        public ProfileServiceUnitTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _loggerMock = new Mock<ILogger<ProfileService>>();
            _profileService = new ProfileService(_userRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task UpdateProfileAsync_ShouldReturnSuccess_WhenUserExists()
        {
            var existingUser = CreateTestUser();
            var userId = existingUser.Id;
            var request = new UpdateProfileRequest
            (
                NickName: "NewNick",
                FirstName:  "NewFirst",
                LastName:  "NewLast",
                DateOfBirth:  "2000-05-15",
                Sex:  1,
                Status:  0,
                PhotoUrl:  "testUrl"
            );

            _userRepositoryMock
                .Setup(r => r.GetByIdWithProfileAsync(userId))
                .ReturnsAsync(existingUser);

            _userRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            var result = await _profileService.UpdateProfileAsync(userId, request);

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);

            Assert.Equal("NewNick", existingUser.NickName);
            Assert.Equal("NewFirst", existingUser.FirstName);
            Assert.Equal("NewLast", existingUser.LastName);
            Assert.Equal(new DateOnly(2000, 5, 15), existingUser.DateOfBirth);
            Assert.Equal(Sex.Female, existingUser.Sex);
            Assert.Equal(UserStatus.Student, existingUser.Status);
            Assert.NotNull(existingUser.Photo);
            Assert.Equal("testUrl", existingUser.Photo);

            _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
        }

        [Fact]
        public async Task UpdateProfileAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            var userId = Guid.NewGuid();
            var request = new UpdateProfileRequest
            (
                NickName: "Nick",
                FirstName:  null,
                LastName:  null,
                DateOfBirth:  "2000-05-15",
                Sex:  1,
                Status:  0,
                PhotoUrl:  null
            );
            _userRepositoryMock
                .Setup(r => r.GetByIdWithProfileAsync(userId))
                .ReturnsAsync((User?)null);

            var result = await _profileService.UpdateProfileAsync(userId, request);

            Assert.False(result.Success);
            Assert.Equal("User not found", result.ErrorMessage);

            _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        }
        [Fact]
        public async Task GetProfileAsync_ShouldReturnUser_WhenUserExists()
        {
            var userId = Guid.NewGuid();
            var expectedUser = CreateTestUser();

            _userRepositoryMock
                .Setup(r => r.GetByIdWithProfileAsync(userId))
                .ReturnsAsync(expectedUser);

            var result = await _profileService.GetProfileAsync(userId);

            Assert.Equal(expectedUser, result);
        }

        [Fact]
        public async Task GetProfileAsync_ShouldReturnNull_WhenUserDoesNotExist()
        {
            var userId = Guid.NewGuid();

            _userRepositoryMock
                .Setup(r => r.GetByIdWithProfileAsync(userId))
                .ReturnsAsync((User?)null);

            var result = await _profileService.GetProfileAsync(userId);

            Assert.Null(result);
        }
    
    

    private User CreateTestUser()
        {
            var user = new User("testuser", "pass123")
            {
                NickName = "Nick",
                FirstName = "First",
                LastName = "Last",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Sex = Sex.Male,
                Status = UserStatus.Student,
                Photo = "testUrl"
            };
            return user;
        }
    }
}