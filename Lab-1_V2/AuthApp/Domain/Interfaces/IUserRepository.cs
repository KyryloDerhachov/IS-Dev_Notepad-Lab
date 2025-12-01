using AuthApp.Domain.Entities;

namespace AuthApp.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}