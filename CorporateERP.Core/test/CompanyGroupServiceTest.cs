using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using Moq;
using Xunit;

namespace CorporateERP.Core.test
{
    public class CompanyGroupServiceTest
    {

        private readonly Mock<ICompanyGroupRepository> _companyGroupRepoMock = new();

        public CompanyGroupServiceTest()
        {
            
        }

        [Fact]
        public async Task test_AddMethod_AddsCompanyGroupWithProperValues()
        {
            var companyGroupSerivce = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupCreateDto();
            dto.Name = "Company";
            dto.Location = "Location";
            await companyGroupSerivce.Add(dto);

            _companyGroupRepoMock.Verify(a => a.Add(It.Is<CompanyGroupEntity>(x=>x.Name==dto.Name && x.Location==dto.Location && x.CreatedDate==DateOnly.FromDateTime(DateTime.Now))),Times.Once);

        }

        [Fact]
        public async Task test_WhenCompanyGroupIsNotFoundInDB_MethodThrowsException()
        {
            var companyGroupSerivce = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupUpdateDto();
            dto.Id= 1;
            dto.Name = "Company";
            dto.Location = "Location";
          await  Assert.ThrowsAsync<Exception>(async()=> await companyGroupSerivce.Update(dto));
        }

        [Fact]

        public async Task test_WhenCompanyGroupIsFound_CompanyGroupIsUpdatedWithProperValues()
        {
            var companyGroupSerivce = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupUpdateDto();
            dto.Id = 1;
            dto.Name = "Company";
            dto.Location = "Location";

            var companyGroup = new CompanyGroupEntity("Old","old");

            _companyGroupRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(companyGroup);

           await companyGroupSerivce.Update(dto);


            _companyGroupRepoMock.Verify(a => a.Update(It.Is<CompanyGroupEntity>(x => x.Name == dto.Name && x.Location == dto.Location)), Times.Once);
        }
    }
}
