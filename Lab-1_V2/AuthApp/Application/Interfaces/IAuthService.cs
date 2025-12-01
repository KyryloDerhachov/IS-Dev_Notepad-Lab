using AuthApp.Application.DTOs;

namespace AuthApp.Application.Interfaces;


public interface IAuthService
{
    Task<LoginResult> LoginAsync(string username, string password);
}
