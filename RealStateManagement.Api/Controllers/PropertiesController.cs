using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Application.Services.Implementations;
using RealStateManagement.Application.Services.Interfaces;
using System.Threading;

namespace RealStateManagement.Api.Controllers
{
    [Route("[controller]")]
    public class PropertiesController : ApiController
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogger<PropertiesController> _logger;

        public PropertiesController(ILogger<PropertiesController> logger,
            IPropertyService propertyService)
        {
            _logger = logger;
            _propertyService = propertyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllPropertiesRequest request, CancellationToken cancellationToken)
        {

            var authResult = await _propertyService.GetAllAsync(request, cancellationToken);

            return authResult.Match(
                authResult => base.Ok(authResult),
                Problem);
        }

        [Route("{Id}")]
        [HttpGet]
        public async Task<IActionResult> GetByIdAsyn(Guid Id, CancellationToken cancellationToken)
        {
            var authResult = await _propertyService.GetByIdAsync(Id, cancellationToken);

            if(authResult.Value == null)
            {
                return NotFound();
            }

            return authResult.Match(
                authResult => base.Ok(authResult),
                Problem);
        }
    }
}
