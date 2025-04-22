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
        public CompanyGroupTest()
        {

        }

        [Fact]

        public void test_WhenCompanyGroupIsActivated_StatusShouldBeActive()
        {
            var x = new CompanyGroupEntity("x", "l");
            x.Activate();
            Assert.True(x.IsActive());
            Assert.Equal(CompanyGroupEntity.Active, x.Status);

        }


        [Fact]
        public void test_WhenNewCompanyGroupIsCreated_CompanyGroupIsCreatedWithProperValues()
        {
            var n = "name";
            var l = "location";
            var x = new CompanyGroupEntity(n, l);
            Assert.Equal(x.Name, n);
            Assert.Equal(x.Location, l);
            Assert.True(x.IsActive());
        }
    }
}
