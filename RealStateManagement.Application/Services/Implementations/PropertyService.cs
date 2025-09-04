using AutoMapper;
using ErrorOr;
using Microsoft.Extensions.Logging;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Common;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Application.Services.Interfaces;

namespace RealStateManagement.Application.Services.Implementations
{
    public class PropertyService : BaseService, IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IMapper _mapper;

        public PropertyService(IServiceProvider serviceProvider,
            ILogger<PropertyService> logger,
            IPropertyRepository propertyRepository,
            IMapper mapper) : base(serviceProvider, logger)
        {
            _propertyRepository = propertyRepository;
            _mapper = mapper;
        }

        public async Task<ErrorOr<PagedResponse<PropertyDto>>> GetAllAsync(GetAllPropertiesRequest request, CancellationToken token)
        {
            var validationResult = await ValidateAsync<GetAllPropertiesRequest>(request);

            if (!validationResult.Value)
            {
                return validationResult.Errors;
            }

            var result = await _propertyRepository.GetAllAsync(request, token);
            var itemCount = await _propertyRepository.GetCountAsync(request, token);

            return new PagedResponse<PropertyDto>
            {
                Items = _mapper.Map<List<PropertyDto>>(result),
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = itemCount,
            };
        }


        public async Task<ErrorOr<PropertyDto?>> GetByIdAsync(Guid Id, CancellationToken token)
        {
            //if (Guid.TryParse(Id, out Guid _))
            //{
            //    Error.Validation(
            //        code: "Property.InvalidGuid",
            //        description: "Please enter a valid Id");
            //}

            var result = await _propertyRepository.GetByIdAsync(Id, token);

            return _mapper.Map<PropertyDto>(result);
        }
    }
}
