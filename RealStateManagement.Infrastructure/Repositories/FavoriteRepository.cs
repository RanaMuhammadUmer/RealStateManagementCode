using ErrorOr;
using Microsoft.EntityFrameworkCore;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Domain.Entities.RealState;
using RealStateManagement.Domain.Entities.Users;
using RealStateManagement.Infrastructure.Common.Persistence;

namespace RealStateManagement.Infrastructure.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly RealStateManagementDbContext _dbContext;

        public FavoriteRepository(RealStateManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Favorite>> GetAllAsync(Guid userId, CancellationToken token)
        {
            return await _dbContext.Favorites
                .Where(x => x.UserId == userId)
                .ToListAsync(token);
        }

        public async Task<bool> ExistsByUserAndPropertyIdAsync(Guid userId, Guid propertyId, CancellationToken token)
        {
            return await _dbContext.Favorites.AnyAsync(user => user.UserId == userId && user.PropertyId == propertyId, token);
        }

        public async Task AddFavoriteAsync(Favorite favorite, CancellationToken token)
        {
            await _dbContext.AddAsync(favorite, token);
        }

    }
}
