using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid id, string email, UserRole role, string name);
    (Guid Id, UserRole Role)? ValidateToken(string token);
}
