using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}