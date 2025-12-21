
using AuthApp.Application.DTOs;
using AuthApp.Application.Services;


public interface INoteService
{
    Task<List<NoteDto>> GetNotesAsync(Guid userId, string? titleFilter = null, DateTime? dateFrom = null);
    Task<NoteDto?> GetNoteByIdAsync(Guid noteId, Guid userId);
    Task<NoteDto> CreateNoteAsync(Guid userId, CreateOrUpdateNoteRequest request);
    Task<ServiceResult> UpdateNoteAsync(Guid noteId, Guid userId, CreateOrUpdateNoteRequest request);
    Task<ServiceResult> DeleteNoteAsync(Guid noteId, Guid userId);
}