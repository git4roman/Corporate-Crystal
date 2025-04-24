using CorporateERP.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.UserId)
                   .IsRequired()
                   .HasColumnName("user_id");

            builder.Property(x => x.Username)
                   .IsRequired()
                   .HasMaxLength(50)
                   .HasColumnName("username");

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("email");

            builder.Property(x => x.Address)
                   .HasMaxLength(200)
                   .HasColumnName("address");

            builder.Property(x => x.PhoneNumber)
                   .HasMaxLength(20)
                   .HasColumnName("phone_number");

            builder.Property(x => x.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(255)
                   .HasColumnName("password_hash");

            builder.Property(x => x.CreatedDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .HasColumnName("created_date");

            builder.Property(x => x.BranchId)
                   .HasColumnName("branch_id");

            builder.HasOne(x => x.Branch)
                   .WithMany(x => x.Users)
                   .HasForeignKey(x => x.BranchId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    
    
    }
}
