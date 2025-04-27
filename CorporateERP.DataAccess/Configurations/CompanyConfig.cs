using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CorporateERP.Core.src.CompanyFeature;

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
                   .HasColumnName("company_name")
                   .HasColumnType("varchar(100)");
            builder.Property(x => x.Location)
                   .IsRequired()
                   .HasMaxLength(200)
                   .HasColumnName("location")
                   .HasColumnType("varchar(100)");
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

            builder.Property(x => x.CompanyGroupId)
                   .HasColumnName("company_group_id");
            builder.HasOne(x => x.CompanyGroup)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyGroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasColumnName("status")
                .HasMaxLength(10)
                .HasColumnType("varchar(10)");


        }
    }
    }



