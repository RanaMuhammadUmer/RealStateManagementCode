using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Application.Services.Interfaces;
using System.Security.Claims;

namespace RealStateManagement.Api.Controllers
{
    [Route("[controller]")]
    [Authorize]
    public class FavoritesController : ApiController
    {
        private readonly IFavoritesServices _FavoritesService;
        private readonly ILogger<PropertiesController> _logger;

        public FavoritesController(ILogger<PropertiesController> logger, IFavoritesServices favoritesService)
        {
            _logger = logger;
            _FavoritesService = favoritesService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst("id")?.Value!);

            var authResult = await _FavoritesService.GetAllAsync(userId, cancellationToken);

            return authResult.Match(
                authResult => base.Ok(authResult),
                Problem);
        }

        [HttpPost("{propertyId}")]
        public async Task<IActionResult> AddFavorite(Guid propertyId, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst("id")?.Value!);

            var authResult = await _FavoritesService.AddFavoriteAsync(userId, propertyId, cancellationToken);

            return authResult.Match(
                authResult => base.Ok(authResult),
                Problem);
        }
    }
}
