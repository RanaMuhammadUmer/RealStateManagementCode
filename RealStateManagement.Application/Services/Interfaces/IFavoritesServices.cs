using ErrorOr;
using RealStateManagement.Application.Dto.Property;

namespace RealStateManagement.Application.Services.Interfaces
{
    public interface IFavoritesServices
    {
        Task<ErrorOr<List<FavoriteDto>>> GetAllAsync(Guid UserId, CancellationToken token);

        Task<ErrorOr<FavoriteDto>> AddFavoriteAsync(Guid UserId, Guid PropertyId, CancellationToken token);
    }
}
