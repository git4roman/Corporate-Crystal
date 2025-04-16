using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Company_ERP.Models;

namespace Company_ERP.Configurations
{
    public class CompanyGroupConfig : IEntityTypeConfiguration<CompanyGroup>
    {
        public void Configure(EntityTypeBuilder<CompanyGroup> builder)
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
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .HasColumnName("created_date");                     
        }
    }


}