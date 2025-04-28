
using CorporateERP.Configurations;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.RoleFeature;
using CorporateERP.Core.src.UserFeature;
using CorporateERP.DataAccess.Configurations;
using Microsoft.EntityFrameworkCore;
using Moq;


namespace CorporateERP.DataAccess.Data
{
    public class AppDbContext : DbContext
    {
     
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
             public DbSet<CompanyGroupEntity> CompanyGroups { get; set; }
        public DbSet<CompanyEntity> Companies { get; set; }
        public DbSet<BranchEntity> Branches { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserEntity> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            modelBuilder.ApplyConfiguration(new CompanyGroupConfig());
            modelBuilder.ApplyConfiguration(new CompanyConfig());
            modelBuilder.ApplyConfiguration(new BranchConfig());
            modelBuilder.ApplyConfiguration(new RoleConfig());
            modelBuilder.ApplyConfiguration(new UserConfig());
            base.OnModelCreating(modelBuilder);
            DataSeeder.Seed(modelBuilder);






        }

    }
}

    

