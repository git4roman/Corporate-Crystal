using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using Xunit;

namespace CorporateERP.Core.test
{
    public class CompanyGroupTest
    {
        public class TestCompanyGroupEntity : CompanyGroupEntity
        {
            public TestCompanyGroupEntity() : base()
            {

            }
        }

        [Fact]
        public void test_ProtectedCompanyGroupConstructor_CanBeUsed()
        {
            var derived = new TestCompanyGroupEntity();
            Assert.NotNull(derived);
        }

        [Fact]

        public void test_WhenCompanyGroupIsActivated_StatusShouldBeActive()
        {
            var x = new CompanyGroupEntity("x", "l");
            Assert.True(x.IsActive());
            Assert.Equal(CompanyGroupEntity.Active, x.Status);
        }


        [Fact]
        public void test_WhenNewCompanyGroupIsCreated_CompanyGroupIsCreatedWithProperValues()
        {
            var n = "name";
            var l = "location";
            var x = new CompanyGroupEntity(n, l);
            x.Activate();
            Assert.Equal(x.Name, n);
            Assert.Equal(x.Location, l);
            Assert.True(x.IsActive());
        }

        [Fact]
        public void test_WhenCompanyGroupIsDeactivated_CompanyGroupStatusShouldBeInActive()
        {
            var n = "name";
            var l = "location";
            var x = new CompanyGroupEntity(name: n, location: l);
            x.Deactivate();
            Assert.False(x.IsActive());
        }
        
    }
}
