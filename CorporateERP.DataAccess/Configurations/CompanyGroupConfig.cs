using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CorporateERP.Core.src.CompanyGroupFeature;

namespace CorporateERP.Configurations
{
    public class CompanyGroupConfig : IEntityTypeConfiguration<CompanyGroupEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyGroupEntity> builder)
        {
            builder.ToTable("company_groups");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .IsRequired()
                .HasColumnName("group_id");
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("group_name");
            builder.Property(x => x.Location)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("location");
            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("status");
            // MySQL compatible date handling
            builder.Property(x => x.CreatedDate)
                .HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v))
                .HasColumnType("date")
                .HasColumnName("date_only");

            // MySQL compatible time handling
            builder.Property(x => x.CreatedTime)
                .HasConversion(
                    v => v.ToTimeSpan(),
                    v => TimeOnly.FromTimeSpan(v))
                .HasColumnType("time")
                .HasColumnName("time_only");
        }
    }


}