namespace AuthApp.Application.DTOs;

public record NoteDto( Guid Id ,
    string Title,
    string Content,
    DateTime CreatedAt,
    DateTime? UpdatedAt );