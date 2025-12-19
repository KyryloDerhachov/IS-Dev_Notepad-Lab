namespace AuthApp.Application.DTOs;

public record LoginResponse(bool Success,
    string? ErrorMessage = null,
    string? token = null);