using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.RoleFeature;
using CorporateERP.Core.src.UserFeature;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Data
{
    public static class DataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<CompanyGroupEntity>().HasData(
            //    new CompanyGroupEntity("Panchakanya Group", "Lalitpur") { Id = 1 },
            //    new CompanyGroupEntity("Chaudhary Group", "Kathmandu") { Id = 2 },
            //    new CompanyGroupEntity("Khetan Group", "Kathmandu") { Id = 3 },
            //    new CompanyGroupEntity("Dugar Group", "Biratnagar") { Id = 4 }
            //);

            //modelBuilder.Entity<CompanyEntity>().HasData(
            //    new CompanyEntity("Panchakanya Steel", "Bhaktapur", 1) { Id = 1 },
            //    new CompanyEntity("Panchakanya Hydropower", "Ilam", 1) { Id = 2 },
            //    new CompanyEntity("CG Foods", "Nawalparasi", 2) { Id = 3 },
            //    new CompanyEntity("CG Electronics", "Kathmandu", 2) { Id = 4 },
            //    new CompanyEntity("Gorkha Brewery", "Kathmandu", 3) { Id = 5 },
            //    new CompanyEntity("Laxmi Bank", "Kathmandu", 3) { Id = 6 },
            //    new CompanyEntity("Dugar Automobiles", "Biratnagar", 4) { Id = 7 },
            //    new CompanyEntity("Dugar Foods", "Birgunj", 4) { Id = 8 }
            //);

            //modelBuilder.Entity<BranchEntity>().HasData(
            //    new BranchEntity("Panchakanya Steel - Kathmandu", "Kathmandu", 1) { Id = 1 },
            //    new BranchEntity("Panchakanya Steel - Pokhara", "Pokhara", 1) { Id = 2 },
            //    new BranchEntity("Panchakanya Hydropower - Ilam", "Ilam", 2) { Id = 3 },
            //    new BranchEntity("CG Foods - Nawalparasi", "Nawalparasi", 3) { Id = 4 },
            //    new BranchEntity("CG Foods - Sunsari", "Sunsari", 3) { Id = 5 },
            //    new BranchEntity("CG Electronics - Kathmandu", "Kathmandu", 4) { Id = 6 },
            //    new BranchEntity("CG Electronics - Pokhara", "Pokhara", 4) { Id = 7 },
            //    new BranchEntity("Gorkha Brewery - Kathmandu", "Kathmandu", 5) { Id = 8 },
            //    new BranchEntity("Laxmi Bank - Kathmandu", "Kathmandu", 6) { Id = 9 },
            //    new BranchEntity("Laxmi Bank - Birgunj", "Birgunj", 6) { Id = 10 },
            //    new BranchEntity("Dugar Automobiles - Biratnagar", "Biratnagar", 7) { Id = 11 },
            //    new BranchEntity("Dugar Automobiles - Kathmandu", "Kathmandu", 7) { Id = 12 },
            //    new BranchEntity("Dugar Foods - Birgunj", "Birgunj", 8) { Id = 13 },
            //    new BranchEntity("Dugar Foods - Janakpur", "Janakpur", 8) { Id = 14 }
            //);

            //modelBuilder.Entity<RoleEntity>().HasData(
            //    new RoleEntity("Chief Executive Officer") { Id = 1 },
            //    new RoleEntity("Chief Financial Officer") { Id = 2 },
            //    new RoleEntity("Chief Operating Officer") { Id = 3 },
            //    new RoleEntity("Chief Technology Officer") { Id = 4 },
            //    new RoleEntity("Human Resources Manager") { Id = 5 },
            //    new RoleEntity("Marketing Manager") { Id = 6 },
            //    new RoleEntity("Sales Manager") { Id = 7 },
            //    new RoleEntity("Operations Manager") { Id = 8 }
            //);           

        }
    }
}
