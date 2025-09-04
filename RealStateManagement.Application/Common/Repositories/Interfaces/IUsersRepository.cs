using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Application.Common.Repositories.Interfaces;

public interface IUsersRepository
{
    Task AddUserAsync(User user, CancellationToken token);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken token);
    Task<User?> GetByEmailAsync(string email, CancellationToken token);
    Task<User?> GetByIdAsync(Guid userId, CancellationToken token);
    Task UpdateAsync(User user);
}