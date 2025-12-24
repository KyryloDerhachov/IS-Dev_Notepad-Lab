namespace AuthApp.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; internal set; }
    public string Password { get; internal set; }
    public string? NickName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Sex Sex { get; set; }
    public UserStatus Status { get; set; }
    
    public bool IsActive { get; internal set; } = true;
    public string Role { get; internal set; } = "regularUser";
    
    public string? Photo { get; set; }

    //public byte[]? Photo { get; set; }
    public User(string username, string password)
    {
        Id = Guid.NewGuid();
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Password = password ?? throw new ArgumentNullException(nameof(password));
    }

    public bool VerifyPassword(string password)
    {
        return password.Equals(Password);
    }
    public bool IsAdmin() => 
        string.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase);

    public bool HasAccess() => 
        IsActive || IsAdmin();
}
public enum Sex
    {
        Male,
        Female,
    }

    public enum UserStatus
    {
        Student,
        Teacher
    }