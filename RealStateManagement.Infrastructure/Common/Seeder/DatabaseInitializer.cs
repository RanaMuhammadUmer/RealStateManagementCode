using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealStateManagement.Infrastructure.Common.Persistence;

namespace RealStateManagement.Infrastructure.Common.Seeder
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RealStateManagementDbContext>();

            await dbContext.Database.EnsureCreatedAsync();
        }
    }

}
