using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Company_ERP.Models;

namespace Company_ERP.Configurations
{
    public class CompanyConfig : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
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
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .HasColumnName("created_date");
            builder.Property(x => x.CGroupId)
                   .HasColumnName("c_group_id");
            builder.HasOne(x => x.CGroup)
                   .WithMany(x => x.Companies)
                   .HasForeignKey(x => x.CGroupId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.Branches)
                   .WithOne()
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);
            
        }
    }
    }



