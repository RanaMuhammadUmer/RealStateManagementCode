using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealStateManagement.Domain.Entities.RealState;

namespace RealStateManagement.Infrastructure.Common.EntityConfigurations
{
    class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasMaxLength(36);
            builder.Property(x => x.UserId).HasMaxLength(36);
            builder.Property(x => x.PropertyId).HasMaxLength(36);
        }
    }
}
