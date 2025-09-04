using Microsoft.EntityFrameworkCore;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Domain.Entities.Users;
using RealStateManagement.Infrastructure.Common.Persistence;

namespace RealStateManagement.Infrastructure.Repositories;

public class UsersRepository : IUsersRepository
{
    private readonly RealStateManagementDbContext _dbContext;

    public UsersRepository(RealStateManagementDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddUserAsync(User user, CancellationToken token)
    {
        await _dbContext.AddAsync(user, token);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken token)
    {
        return await _dbContext.Users.AnyAsync(user => user.Email == email, token);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken token)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(user => user.Email == email, token);
    }

    public async Task<User?> GetByIdAsync(Guid userId, CancellationToken token)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId, token);
    }

    public Task UpdateAsync(User user)
    {
        _dbContext.Update(user);

        return Task.CompletedTask;
    }
}
