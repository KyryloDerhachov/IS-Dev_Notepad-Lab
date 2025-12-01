using AuthApp.Application.Interfaces;
using AuthApp.Application.DTOs;
using AuthApp.Domain.Interfaces;

namespace AuthApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        _logger.LogInformation("User login attempt: {Username}", username);

        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null || !user.VerifyPassword(password))
        {
            _logger.LogWarning("Failed login attempt for user: {Username}", username);
            return new LoginResult(false, "Wrong username or password");
        }

        _logger.LogInformation("Successful user login: {Username}", username);
        return new LoginResult(true);
    }
}