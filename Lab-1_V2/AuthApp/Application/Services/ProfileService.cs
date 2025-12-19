using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;

namespace AuthApp.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(IUserRepository userRepository, ILogger<ProfileService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<UpdateProfileResponse> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
        {
            var user = await _userRepository.GetByIdWithProfileAsync(userId);
            if (user == null)
                return new UpdateProfileResponse(false, "User not found");

            user.NickName = request.NickName;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            if (!string.IsNullOrWhiteSpace(request.DateOfBirth))
            {
                user.DateOfBirth = DateOnly.Parse(request.DateOfBirth);
            }
            user.Sex = (Sex)request.Sex;
            user.Status = (UserStatus)request.Status;
            if (!string.IsNullOrEmpty(request.PhotoUrl))
            {
                user.Photo = request.PhotoUrl;
            }
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Profile updated for user {UserId}", userId);

            return new UpdateProfileResponse(true);
        }

        public async Task<User?> GetProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdWithProfileAsync(userId);
            return user;
        }
        public async Task UpdatePhotoAsync(Guid userId, string photoUrl)
        {
            var user = await _userRepository.GetByIdWithProfileAsync(userId);
            if (user == null) return;

            user.Photo = photoUrl;
            await _userRepository.UpdateAsync(user);
        }

    }
}
