using AuthApp.Application.Interfaces;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using AuthApp.Infrastructure.Data;
using MongoDB.Driver;

namespace AuthApp.Infrastructure.Repositories;

public class MongoNoteRepository : INoteRepository
{
    private readonly IMongoCollection<Note> _notes;

    public MongoNoteRepository(MongoDbContext context)
    {
        _notes = context.GetCollection<Note>("Notes");
    }

    public async Task<List<Note>> GetAllAsync(Guid userId)
    {
        var filter = Builders<Note>.Filter.Eq(n => n.UserId, userId);

        return await _notes.Find(filter).ToListAsync();
    }

    public async Task<Note?> GetByIdAsync(Guid id)
    {
        return await _notes.Find(n => n.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Note> AddAsync(Note note)
    {
        await _notes.InsertOneAsync(note);
        return note;
    }

    public async Task UpdateAsync(Note note)
    {
        await _notes.ReplaceOneAsync(n => n.Id == note.Id, note);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _notes.DeleteOneAsync(n => n.Id == id);
    }
}