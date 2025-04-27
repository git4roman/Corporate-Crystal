using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using Xunit;

namespace CorporateERP.Core.test
{
    public class CompanyTest
    {
        private class TestCompanyEntity: CompanyEntity
        {
            public TestCompanyEntity() : base()
            {
                //CompanyEntity ko constructor
            }
        }
        [Fact]
        public void test_ProtectedConstructor_CanBeUsedByDerivedClass()
        {
            var derived = new TestCompanyEntity();
            Assert.NotNull(derived);
        }

        [Fact]
        public void test_WhenCompanyGroupIsCreated_CompanyShouldHaveProperValues()
        {
            var name = "CompanyName";
            var location = "CompanyLocation";
            int groupid = 2;
            var companyGroup = new CompanyGroupEntity("CompanyGroup", "GroupLocation");

            var x = new CompanyEntity("name", "location",2);
            x.Name = name;
            x.Location = location;
            x.CompanyGroupId=groupid;
            x.CompanyGroup= companyGroup;
            x.Activate();
            Assert.Equal(x.Name,name);
            Assert.Equal(x.Location,location);
            Assert.Equal(x.CompanyGroupId,groupid);
            Assert.Equal(x.Status,CompanyEntity.Active);
            Assert.Equal(x.CompanyGroup,companyGroup);
            Assert.NotNull(x.CompanyGroup);
            Assert.True(x.IsActive());

        }

        [Fact]
        public void test_WhenCompanyIsDeactivated_CompanyStatusShouldBeDeactivate()
        {
            var name = "CompanyName";
            var location = "CompanyLocation";
            int id = 2;
            var x = new CompanyEntity(name, location, id);
            x.Deactivate();
            Assert.False(x.IsActive());
        }
    }
}
