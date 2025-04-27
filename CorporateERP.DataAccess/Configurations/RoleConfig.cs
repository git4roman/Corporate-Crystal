using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CorporateERP.Core.src.RoleFeature;

namespace CorporateERP.DataAccess.Configurations
{
    public class RoleConfig : IEntityTypeConfiguration<RoleEntity>
    {
        public void Configure(EntityTypeBuilder<RoleEntity> builder)
        {
            builder.ToTable("roles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .HasColumnName("role_id");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasColumnName("role_name")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

        }
    }
}