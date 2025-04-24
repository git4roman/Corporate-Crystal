//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Microsoft.EntityFrameworkCore;
//using CorporateERP.Models;
//using Erp.Core.CompanyGroupFeature;

//namespace CorporateERP.Configurations
//{
//    public class CompanyGroupConfig : IEntityTypeConfiguration<CompanyGroupEntity>
//    {
//        public void Configure(EntityTypeBuilder<CompanyGroupEntity> builder)
//        {
//            builder.ToTable("company_groups");
//            builder.HasKey(x => x.Id);
//            builder.Property(x => x.Id)
//                   .IsRequired()
//                   .HasMaxLength(100)
//                   .HasColumnName("group_id");
//            builder.Property(x => x.Name)
//                   .IsRequired()
//                   .HasMaxLength(100)
//                   .HasColumnName("group_name");
//            builder.Property(x => x.Location)
//                   .IsRequired()
//                   .HasMaxLength(200)
//                   .HasColumnName("location");
//            builder.Property(x => x.CreatedDate)
//                   .IsRequired()
//                   .HasDefaultValueSql("GETUTCDATE()")
//                   .ValueGeneratedOnAdd()
//                   .HasColumnName("created_date");                     
//        }
//    }


//}