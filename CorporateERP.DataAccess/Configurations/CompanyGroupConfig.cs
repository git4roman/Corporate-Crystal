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
                   .HasMaxLength(100)
                   .HasColumnName("group_id");
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("group_name");
            builder.Property(x => x.Location)
                   .IsRequired()
                   .HasMaxLength(200)
                   .HasColumnName("location");
            builder.Property(x => x.CreatedDate)
    .HasConversion(
        v => v.ToDateTime(TimeOnly.MinValue),
        v => DateOnly.FromDateTime(v))
    .HasColumnType("date")  // Use date type for CreatedDate
    .HasDefaultValueSql("CONVERT(date, GETUTCDATE())")  // Explicitly convert to date type
    .ValueGeneratedOnAdd()
    .HasColumnName("date_only");

            builder.Property(x => x.CreatedTime)
                .HasConversion(
                    v => v.ToTimeSpan(),  // Simplified conversion to TimeSpan
                    v => TimeOnly.FromTimeSpan(v))  // From TimeSpan to CreatedTime
                .HasColumnType("time")  // Use time type for CreatedTime
                .HasDefaultValueSql("CONVERT(time, GETUTCDATE())")
                .ValueGeneratedOnAdd()
                .HasColumnName("time_only");

        }
    }


}