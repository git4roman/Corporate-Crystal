
using CorporateERP.Configurations;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.RoleFeature;
using CorporateERP.DataAccess.Configurations;
using Microsoft.EntityFrameworkCore;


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

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=localhost;Database=GroupDB;TrustServerCertificate=True;Trusted_Connection=True");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            modelBuilder.ApplyConfiguration(new CompanyGroupConfig());
            modelBuilder.ApplyConfiguration(new CompanyConfig());
            modelBuilder.ApplyConfiguration(new BranchConfig());
            base.OnModelCreating(modelBuilder);
        }
    }
}

    

