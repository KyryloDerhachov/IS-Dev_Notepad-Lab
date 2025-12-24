using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;

namespace AuthApp.Application.Interfaces;

public interface IAdminService
{
    Task SetUserRoleAsync(Guid userId, string newRole);
    Task ActivateUserAsync(Guid userId);
    Task DeactivateUserAsync(Guid userId);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> CreateUserAsync(AdminCreateOrUpdateUserRequest request);
    Task UpdateUserAsync(Guid userId, AdminCreateOrUpdateUserRequest request);
    Task DeleteUserAsync(Guid userId);
}