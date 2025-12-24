using AuthApp.Domain.Entities;

namespace AuthApp.Application.DTOs;

public record AdminCreateOrUpdateUserRequest(
    string Username,
    string Password = "pass",
    string? Email = null,
    string? NickName = null,
    string? FirstName = null,
    string? LastName = null,
    DateOnly? DateOfBirth = null,
    Sex Sex = Sex.Male,
    UserStatus Status = UserStatus.Student,
    string? Photo = null,
    string Role = "regularUser",
    bool IsActive = true
);