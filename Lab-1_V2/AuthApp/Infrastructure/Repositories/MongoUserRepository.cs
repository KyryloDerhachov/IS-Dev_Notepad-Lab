using AuthApp.Application.Interfaces;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using AuthApp.Infrastructure.Data;
using MongoDB.Driver;

namespace AuthApp.Infrastructure.Repositories;

public class MongoUserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;

    public MongoUserRepository(MongoDbContext context)
    {
        _users = context.GetCollection<User>("Users");
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByIdWithProfileAsync(Guid id)
    {
        return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(User user)
    {
        await _users.ReplaceOneAsync(u => u.Id == user.Id, user);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _users.Find(_ => true).ToListAsync();
    }
    public async Task DeleteAsync(Guid userId)
    {
        await _users.DeleteOneAsync(u => u.Id == userId);
    }

    public async Task AddAsync(User user)
    {
        await _users.InsertOneAsync(user);
    }
}