using CorporateERP.Core.src.UserFeature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorporateERP.DataAccess.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.ToTable("users");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .HasColumnName("id");

            builder.Property(x => x.Username)
                .IsRequired()
                .HasColumnName("username")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(x => x.RoleId)
                .IsRequired()
                .HasColumnName("role_id");

            builder.HasOne(x => x.Role)
               .WithMany()  
               .HasForeignKey(x => x.RoleId) 
               .OnDelete(DeleteBehavior.Restrict);


            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasColumnName("first_name")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasColumnName("last_name")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(x => x.Email)
                .IsRequired()
                .HasColumnName("email")
                .HasMaxLength(255)
                .HasColumnType("varchar(255)");

            builder.Property(x => x.PasswordHash)
                .IsRequired()
                .HasColumnName("password_hash")
                .HasColumnType("varchar(255)");

            builder.Property(x => x.Location)
                .HasColumnName("location")
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            builder.Property(x => x.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            builder.Property(x => x.Gender)
                .HasColumnName("gender")
                .HasMaxLength(10)
                .HasColumnType("varchar(10)");
            builder.Property(x => x.Status)
                .IsRequired()
                .HasColumnName("status")
                .HasMaxLength(10)
                .HasColumnType("varchar(10)");
            builder.Property(x => x.CreatedDate)
                .HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v))
                .HasColumnType("date")
                .HasColumnName("created_date");

            // MySQL compatible time handling
            builder.Property(x => x.CreatedTime)
                .HasConversion(
                    v => v.ToTimeSpan(),
                    v => TimeOnly.FromTimeSpan(v))
                .HasColumnType("time")
                .HasColumnName("created_time");


        }
    }
}
