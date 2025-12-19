using AuthApp.Application.DTOs;

namespace AuthApp.Application.Interfaces;


public interface IAuthService
{
    Task<LoginResponse> LoginAsync(string username, string password);
}
