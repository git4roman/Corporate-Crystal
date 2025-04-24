using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CorporateERP.Core.src.Entities;

namespace CorporateERP.Configurations
{
    public class CompanyConfig : IEntityTypeConfiguration<CompanyEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyEntity> builder)
        {
            builder.ToTable("companies");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).IsRequired().HasColumnName("id");
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("company_name");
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

            builder.Property(x => x.CreateTime)
                .HasConversion(
                    v => v.ToTimeSpan(),  // Simplified conversion to TimeSpan
                    v => TimeOnly.FromTimeSpan(v))  // From TimeSpan to CreatedTime
                .HasColumnType("time")  // Use time type for CreatedTime
                .HasDefaultValueSql("CONVERT(time, GETUTCDATE())")
                .ValueGeneratedOnAdd()
                .HasColumnName("time_only");
            builder.Property(x => x.CompanyGroupId)
                   .HasColumnName("company_group_id");
            builder.HasOne(x => x.CompanyGroup)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyGroupId)
                   .OnDelete(DeleteBehavior.Cascade);
           
            
        }
    }
    }



