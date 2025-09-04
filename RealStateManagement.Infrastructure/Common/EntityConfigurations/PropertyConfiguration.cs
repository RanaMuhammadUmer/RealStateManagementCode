using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealStateManagement.Domain.Entities.RealState;

namespace RealStateManagement.Infrastructure.Common.EntityConfigurations
{
    internal class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasMaxLength(36);

            builder.Property(x => x.Title).HasMaxLength(50);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.Type).HasMaxLength(150);
            builder.Property(x => x.Type).HasMaxLength(15).HasConversion<string>();

            builder.Property(x => x.CreateBy).HasMaxLength(80);
            builder.Property(x => x.UpdateBy).HasMaxLength(80);
            builder.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
