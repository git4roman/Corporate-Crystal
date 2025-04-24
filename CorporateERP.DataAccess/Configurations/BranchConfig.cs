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
            builder.Property(x=>x.Name).IsRequired().HasColumnName("name").HasMaxLength(100);
            builder.Property(x=>x.Location).IsRequired().HasColumnName("location").HasMaxLength(100);
            builder.Property(x => x.DateOnly)
            .HasColumnType("date")
            .HasDefaultValueSql("CONVERT(date, GETUTCDATE())")
            .ValueGeneratedOnAdd()
            .HasColumnName("date_only");
            builder.Property(x=>x.TimeOnly).HasColumnType("time").HasDefaultValueSql("CONVERT(time, GETUTCDATE())").ValueGeneratedOnAdd().HasColumnName("time_only");

        }
    }
}
