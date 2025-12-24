using AuthApp.Domain.Entities;

namespace AuthApp.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdWithProfileAsync(Guid id);
    Task UpdateAsync(User user);
    Task<IEnumerable<User>> GetAllAsync();
    Task AddAsync(User user);
    Task DeleteAsync(Guid userId);
}