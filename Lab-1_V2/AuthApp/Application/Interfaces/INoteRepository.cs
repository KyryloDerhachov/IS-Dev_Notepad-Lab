using AuthApp.Domain.Entities;

namespace AuthApp.Domain.Interfaces;

public interface INoteRepository
{
    Task<List<Note>> GetAllAsync(Guid userId);
    Task<Note?> GetByIdAsync(Guid id);
    Task<Note> AddAsync(Note note);
    Task UpdateAsync(Note note);
    Task DeleteAsync(Guid id);
}