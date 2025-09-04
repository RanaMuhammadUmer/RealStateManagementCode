using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Domain.Entities.Common.Enums;
using RealStateManagement.Domain.Entities.RealState;
using RealStateManagement.Infrastructure.Common.Persistence;

namespace RealStateManagement.Infrastructure.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly RealStateManagementDbContext _dbContext;

        public PropertyRepository(RealStateManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Property?> GetByIdAsync(Guid Id, CancellationToken token)
        {
            var result = await _dbContext.Properties.FindAsync(Id);

            return result;
        }

        public async Task<List<Property>> GetAllAsync([FromQuery] GetAllPropertiesRequest request, CancellationToken token)
        {
            var query = _dbContext.Properties.AsQueryable();

            if (request.BedRooms > 0)
            {
                query = query.Where(x => x.BedRoom >= request.BedRooms);
            }

            if (request.BathRooms > 0)
            {
                query = query.Where(x => x.BathRoom >= request.BathRooms);
            }


            if (request.Type != null)
            {
                Enum.TryParse<PropertyType>(request.Type, true, out PropertyType type);

                query = query.Where(x => x.Type == type);
            }

            query = query.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize);

            return await query.OrderByDescending(x => x.CreatedDate).ToListAsync(token);
        }

        public async Task<int> GetCountAsync(GetAllPropertiesRequest request, CancellationToken token)
        {
            var query = _dbContext.Properties.AsQueryable();


            if (request.BedRooms > 0)
            {
                query = query.Where(x => x.BedRoom >= request.BedRooms);
            }

            if (request.BathRooms > 0)
            {
                query = query.Where(x => x.BathRoom >= request.BathRooms);
            }


            if (request.Type != null)
            {
                Enum.TryParse<PropertyType>(request.Type, true, out PropertyType type);

                query = query.Where(x => x.Type == type);
            }

            return await query.CountAsync(token);
        }
    }
}
