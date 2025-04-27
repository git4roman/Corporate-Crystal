using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.Core.src.CompanyFeature;
using Xunit;

namespace CorporateERP.Core.test
{
    public class BranchTest
    {
        public class TestBranchEntity : BranchEntity
        {
            public TestBranchEntity() : base()
            {

            }
        }

        [Fact]
        public void test_ProtectedConstructor_CheckWhetherItCanBeDerived()
        {
            var derived = new TestBranchEntity();
            Assert.NotNull(derived);
        }

        [Fact]
        public void test_WhenBranchIsCreated_CheckWhetherBranchIsCreatedWithProperValues()
        {
            var name = "BranchName";
            var location = "Location";
            int CompanyId = 2;
            var company = new CompanyEntity("Company", "Location",3);

            var x = new BranchEntity(name, location, CompanyId);
            x.Name = name;
            x.Location = location;
            x.CompanyId = CompanyId;
            x.Activate();
            x.Company=company;

            Assert.Equal(x.Name,name);
            Assert.Equal(x.Location,location);
            Assert.True(x.IsActive());
            Assert.Equal(x.CompanyId,CompanyId);
            Assert.Equal(x.Company,company);
        }

        [Fact]
        public void test_WhenBranchIsDeactivated_CheckForDeactivation()
        {
            var x = new BranchEntity("Name", "Location", 3);

            x.Deactivate();
            Assert.False(x.IsActive());
        }

    }
}
