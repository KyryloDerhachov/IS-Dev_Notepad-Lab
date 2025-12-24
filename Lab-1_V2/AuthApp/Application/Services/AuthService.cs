using AuthApp.Application.Interfaces;
using AuthApp.Application.DTOs;
using AuthApp.Domain.Interfaces;

namespace AuthApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, ILogger<AuthService> logger, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        _logger.LogInformation("User login attempt: {Username}", username);

        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null || !user.VerifyPassword(password))
        {
            _logger.LogWarning("Failed login attempt for user: {Username}", username);
            return new LoginResponse(false, "Wrong username or password");
        }
        if (!user.HasAccess())
        {
            return new LoginResponse(false, "Your account is disabled.");
        }
        _logger.LogInformation("Successful user login: {Username}", username);
        var token = _jwtService.GenerateToken(user);
        return new LoginResponse(true, token: token);
    }
}