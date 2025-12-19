using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using AuthApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByIdWithProfileAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
    public async Task UpdateAsync(User user)
    {
        var trackedUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id);
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
   
}