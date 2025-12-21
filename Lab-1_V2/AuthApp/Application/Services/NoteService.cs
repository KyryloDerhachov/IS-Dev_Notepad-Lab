using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;


namespace AuthApp.Application.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _noteRepository;

    public NoteService(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    public async Task<List<NoteDto>> GetNotesAsync(Guid userId, string? titleFilter = null, DateTime? dateFrom = null)
    {
        var notes = await _noteRepository.GetAllAsync(userId);

        var query = notes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(titleFilter))
        {
            query = query.Where(n => n.Title.Contains(titleFilter.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (dateFrom.HasValue)
        {
            query = query.Where(n => n.CreatedAt.Date >= dateFrom.Value.Date);
        }

        return query
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NoteDto
            (
                n.Id,
                n.Title ?? string.Empty,
                n.Content ?? string.Empty,
                n.CreatedAt,
                n.UpdatedAt
            ))
            .ToList();
    }

    public async Task<NoteDto?> GetNoteByIdAsync(Guid noteId, Guid userId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);

        if (note == null || note.UserId != userId)
        {
            return null;
        }

        return new NoteDto
        (
            Id: note.Id,
            Title: note.Title ?? string.Empty,
            Content: note.Content ?? string.Empty,
            CreatedAt: note.CreatedAt,
            UpdatedAt: note.UpdatedAt
        );
    }

    public async Task<NoteDto> CreateNoteAsync(Guid userId, CreateOrUpdateNoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("The title of the note is required");
        }

        var note = new Note
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Content = request.Content ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        var createdNote = await _noteRepository.AddAsync(note);

        return new NoteDto(

            Id: createdNote.Id,
            Title: createdNote.Title,
            Content: createdNote.Content,
            CreatedAt: createdNote.CreatedAt,
            UpdatedAt: createdNote.UpdatedAt
        );
    }

    public async Task<ServiceResult> UpdateNoteAsync(Guid noteId, Guid userId, CreateOrUpdateNoteRequest request)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);

        if (note == null || note.UserId != userId)
        {
            return new ServiceResult { Success = false, ErrorMessage = "Note not found" };
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return new ServiceResult { Success = false, ErrorMessage = "Title is required" };
        }

        note.Title = request.Title.Trim();
        note.Content = request.Content ?? string.Empty;
        note.UpdatedAt = DateTime.UtcNow;

        await _noteRepository.UpdateAsync(note);

        return new ServiceResult { Success = true };
    }

    public async Task<ServiceResult> DeleteNoteAsync(Guid noteId, Guid userId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);

        if (note == null || note.UserId != userId)
        {
            return new ServiceResult { Success = false, ErrorMessage = "Note not found" };
        }

        await _noteRepository.DeleteAsync(noteId);

        return new ServiceResult { Success = true };
    }
}

public class ServiceResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}