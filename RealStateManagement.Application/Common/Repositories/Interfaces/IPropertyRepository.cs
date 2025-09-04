using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Domain.Entities.RealState;

namespace RealStateManagement.Application.Common.Repositories.Interfaces
{
    public interface IPropertyRepository
    {
        public Task<List<Property>> GetAllAsync(GetAllPropertiesRequest request, CancellationToken token);

        public Task<Property?> GetByIdAsync(Guid Id, CancellationToken token);

        public Task<int> GetCountAsync(GetAllPropertiesRequest request, CancellationToken token);
    }
}
