namespace AuthApp.Application.DTOs;

public record LoginResult(bool Success, string? ErrorMessage = null);