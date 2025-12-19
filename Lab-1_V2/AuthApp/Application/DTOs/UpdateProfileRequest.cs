namespace AuthApp.Application.DTOs
{
    public record UpdateProfileRequest(
        string NickName,
        string? FirstName,
        string? LastName,
        string DateOfBirth,
        int Sex,
        int Status,
        string? PhotoUrl
    );
}
