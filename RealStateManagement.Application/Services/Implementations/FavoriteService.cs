using AutoMapper;
using ErrorOr;
using Microsoft.Extensions.Logging;
using RealStateManagement.Application.Common.Interfaces;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Application.Services.Interfaces;
using RealStateManagement.Domain.Entities.RealState;

namespace RealStateManagement.Application.Services.Implementations
{
    public class FavoriteService : BaseService, IFavoritesServices
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FavoriteService(IServiceProvider serviceProvider,
            ILogger<FavoriteService> logger,
            IFavoriteRepository favoriteRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork) : base(serviceProvider, logger)
        {
            _favoriteRepository = favoriteRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<FavoriteDto>> AddFavoriteAsync(Guid userId, Guid propertyId, CancellationToken token)
        {
            if (await _favoriteRepository.ExistsByUserAndPropertyIdAsync(userId, propertyId, token))
            {
                return Error.Conflict(description: "Property already exists in favorites");
            }

            var favorite = new Favorite(userId, propertyId);

            await _favoriteRepository.AddFavoriteAsync(favorite, token);
            await _unitOfWork.CommitChangesAsync();

            return new FavoriteDto
            {
                Id = favorite.Id,
                PropertyId = favorite.PropertyId,
                UserId = favorite.UserId
            };
        }

        public async Task<ErrorOr<List<FavoriteDto>>> GetAllAsync(Guid userId, CancellationToken token)
        {
            var result = await _favoriteRepository.GetAllAsync(userId, token);

            return _mapper.Map<List<FavoriteDto>>(result);
        }
    }
}
