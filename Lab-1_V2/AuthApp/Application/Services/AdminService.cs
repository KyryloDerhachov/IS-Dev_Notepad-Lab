using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;

namespace AuthApp.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AdminService> _logger;

    public AdminService(IUserRepository userRepository, ILogger<AdminService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task SetUserRoleAsync(Guid userId, string newRole)
    {
        if (string.IsNullOrWhiteSpace(newRole))
            throw new ArgumentException("Role cannot be empty.");

        var user = await _userRepository.GetByIdWithProfileAsync(userId)
            ?? throw new KeyNotFoundException($"User with id {userId} not found");


        user.Role = newRole.Trim();
        await _userRepository.UpdateAsync(user);

        _logger.LogInformation($"Admin set role '{newRole}' for user {userId}");
    }

    public async Task ActivateUserAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdWithProfileAsync(userId)
            ?? throw new KeyNotFoundException($"User with id {userId} not found");

        user.IsActive = true;
        await _userRepository.UpdateAsync(user);

        _logger.LogInformation($"Admin activated user {userId}");
    }

    public async Task DeactivateUserAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdWithProfileAsync(userId)
            ?? throw new KeyNotFoundException($"User with id {userId} not found");

        user.IsActive = false;
        await _userRepository.UpdateAsync(user);

        _logger.LogInformation($"Admin deactivated user {userId}");
    }


    public async Task<User> CreateUserAsync(AdminCreateOrUpdateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ArgumentException("Login is required");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required");

        var existing = await _userRepository.GetByUsernameAsync(request.Username);
        if (existing != null)
            throw new InvalidOperationException("A user with this login already exists");

        var user = new User(request.Username, request.Password)
        {
            NickName = request.NickName,
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth ?? new DateOnly(2000, 1, 1),
            Sex = request.Sex,
            Status = request.Status,
            Photo = request.Photo,
            Role = request.Role.Trim(),
            IsActive = request.IsActive
        };

        await _userRepository.AddAsync(user);

        _logger.LogInformation($"The administrator created the user {request.Username}");

        return user;
    }
    public async Task UpdateUserAsync(Guid userId, AdminCreateOrUpdateUserRequest request)
{
    var user = await _userRepository.GetByIdWithProfileAsync(userId)
        ?? throw new KeyNotFoundException($"User with id {userId} not found");

    if (!string.IsNullOrWhiteSpace(request.Username))
    {
        var existing = await _userRepository.GetByUsernameAsync(request.Username);
        if (existing != null && existing.Id != userId)
            throw new InvalidOperationException("Login already in use");
        user.Username = request.Username;
    }

    user.NickName = request.NickName ?? user.NickName;
    user.FirstName = request.FirstName ?? user.FirstName;
    user.LastName = request.LastName ?? user.LastName;
    user.DateOfBirth = request.DateOfBirth ?? user.DateOfBirth;
    user.Sex = request.Sex;
    user.Status = request.Status;
    user.Photo = request.Photo ?? user.Photo;
    user.Role = request.Role ?? user.Role;
    user.IsActive = request.IsActive;
    await _userRepository.UpdateAsync(user);
    _logger.LogInformation($"The administrator has updated user {userId}");
}
public async Task DeleteUserAsync(Guid userId)
{
    var user = await _userRepository.GetByIdWithProfileAsync(userId)
        ?? throw new KeyNotFoundException($"User with id {userId} not found");
    if (user.IsAdmin())
        throw new InvalidOperationException("You cannot delete the administrator");

    await _userRepository.DeleteAsync(userId);

    _logger.LogInformation($"The administrator has deleted user {userId}");
}
}