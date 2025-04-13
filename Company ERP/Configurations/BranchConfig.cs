using Company_ERP.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Company_ERP.Configurations
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("branches");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("branch_id");
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("branch_name");
            builder.Property(x => x.Location)
                   .IsRequired()
                   .HasMaxLength(200)
                   .HasColumnName("location");
            builder.Property(x => x.CreatedDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .HasColumnName("created_date");
            builder.Property(x => x.CompanyId)
                   .HasColumnName("company_id");
            builder.HasOne(x => x.Company)
                   .WithMany(x => x.Branches)
                   .HasForeignKey(x => x.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.Users)
                   .WithOne(x => x.Branch)
                   .HasForeignKey(x => x.BranchId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
