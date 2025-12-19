using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;

namespace AuthApp.Application.Interfaces
{
    public interface IProfileService
    {
        Task<UpdateProfileResponse> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
        Task<User?> GetProfileAsync(Guid userId);

        Task UpdatePhotoAsync(Guid userId, string photoUrl);
    }
}
