using ErrorOr;
using RealStateManagement.Domain.Entities.RealState;

namespace RealStateManagement.Application.Common.Repositories.Interfaces
{
    public interface IFavoriteRepository
    {
        public Task<List<Favorite>> GetAllAsync(Guid UserId, CancellationToken token);

        public Task AddFavoriteAsync(Favorite favorite, CancellationToken token);
        Task<bool> ExistsByUserAndPropertyIdAsync(Guid userId, Guid propertyId, CancellationToken token);
    }
}
