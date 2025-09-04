using ErrorOr;
using RealStateManagement.Application.Dto.Common;
using RealStateManagement.Application.Dto.Property;

namespace RealStateManagement.Application.Services.Interfaces
{
    public interface IPropertyService
    {
        Task<ErrorOr<PropertyDto?>> GetByIdAsync(Guid Id, CancellationToken token);

        Task<ErrorOr<PagedResponse<PropertyDto>>> GetAllAsync(GetAllPropertiesRequest request, CancellationToken token);
    }
}
