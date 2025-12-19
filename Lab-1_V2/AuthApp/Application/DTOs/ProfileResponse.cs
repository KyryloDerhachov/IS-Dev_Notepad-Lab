namespace AuthApp.Application.DTOs
{
    public record ProfileResponse(
        Guid? Id,
        string? Username,
        string? NickName,
        string? FirstName,
        string? LastName,
        DateOnly? DateOfBirth,
        int? Sex,
        int? Status,
        string? PhotoUrl
    );
}