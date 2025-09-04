using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Infrastructure.Common.EntityConfigurations;

public class UserConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasMaxLength(36);

        builder.Property(u => u.FirstName).HasMaxLength(80);

        builder.Property(u => u.LastName).HasMaxLength(80);

        builder.Property(u => u.Email).HasMaxLength(50);

        builder.Property("Password").HasMaxLength(250)
            .HasColumnName("Password");

        builder.Property(x => x.CreateBy).HasMaxLength(80);
        builder.Property(x => x.UpdateBy).HasMaxLength(80);
        builder.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
    }
}
