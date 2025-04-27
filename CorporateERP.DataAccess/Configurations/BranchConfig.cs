using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorporateERP.DataAccess.Configurations
{
    public class BranchConfig : IEntityTypeConfiguration<BranchEntity>
    {
        public void Configure(EntityTypeBuilder<BranchEntity> builder)
        {
            builder.ToTable("branches");
            builder.HasKey(x=>x.Id);
            builder.Property(x=>x.Id).IsRequired().HasColumnName("id");
            builder.Property(x=>x.Name).IsRequired().HasColumnName("name").HasMaxLength(100).HasColumnType("varchar(100)");
            builder.Property(x=>x.Location).IsRequired().HasColumnName("location").HasMaxLength(100).HasColumnType("varchar(100)");
            builder.Property(x => x.CompanyId)
                   .HasColumnName("company_id");
            builder.HasOne(x => x.Company)
                   .WithMany()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);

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

            builder.Property(x => x.Status)
                .IsRequired()
                .HasColumnName("status")
                .HasMaxLength(10)
                .HasColumnType("varchar(10)");




        }
    }
}
