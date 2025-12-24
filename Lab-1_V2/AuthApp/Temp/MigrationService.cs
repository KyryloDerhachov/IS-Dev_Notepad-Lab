using AuthApp.Domain.Entities;
using AuthApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class MigrationService
{
    private readonly AppDbContext _pgContext;
    private readonly MongoDbContext _mongoContext;

    public MigrationService(AppDbContext pgContext, MongoDbContext mongoContext)
    {
        _pgContext = pgContext;
        _mongoContext = mongoContext;
    }

    public async Task MigrateAsync()
    {
        var users = await _pgContext.Users.ToListAsync();
        var mongoUsers = _mongoContext.GetCollection<User>("Users");
        await mongoUsers.InsertManyAsync(users);

        var notes = await _pgContext.Notes.ToListAsync();
        var mongoNotes = _mongoContext.GetCollection<Note>("Notes");
        await mongoNotes.InsertManyAsync(notes);

        Console.WriteLine("Migration completed!");
    }
}