namespace AuthApp.Application.DTOs;

public record CreateOrUpdateNoteRequest(
    string? Title = null,
    string? Content = null);