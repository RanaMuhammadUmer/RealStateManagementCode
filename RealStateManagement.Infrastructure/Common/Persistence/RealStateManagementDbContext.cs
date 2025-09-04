using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RealStateManagement.Application.Common.Interfaces;
using RealStateManagement.Domain.Entities.RealState;
using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Infrastructure.Common.Persistence;

public class RealStateManagementDbContext : DbContext, IUnitOfWork
{
    public RealStateManagementDbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<Favorite> Favorites { get; set; } = null!;

    public async Task CommitChangesAsync()
    {
        await SaveChangesAsync();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}