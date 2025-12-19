using AuthApp.Domain.Entities;

namespace AuthApp.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}