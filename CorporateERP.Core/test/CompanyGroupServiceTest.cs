using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using Moq;
using Xunit;

namespace CorporateERP.Core.test
{
    public class CompanyGroupServiceTest
    {

        private readonly Mock<ICompanyGroupRepository> _companyGroupRepoMock = new();

        [Fact]
        public async Task test_GetAll_ReturnsAllCompanyGroups()
        {
            var expectedCompanyGroups = new List<CompanyGroupEntity>
            {
                new CompanyGroupEntity("CompanyGroup A", "Location A"),
                new CompanyGroupEntity("CompanyGroup B", "Location B"),
            };

            _companyGroupRepoMock.Setup(repo => repo.GetAll()).ReturnsAsync(expectedCompanyGroups);

            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);

            var result = await companyGroupService.GetAll();

            Assert.Equal(expectedCompanyGroups.Count, result.Count);
            Assert.Equal(expectedCompanyGroups, result);
        }

        


        [Fact]
        public async Task test_AddMethod_AddsCompanyGroupWithProperValues()
        {
            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupCreateDto();
            dto.Name = "Company";
            dto.Location = "Location";
            await companyGroupService.Add(dto);

            _companyGroupRepoMock.Verify(a => a.Add(It.Is<CompanyGroupEntity>(x=>x.Name==dto.Name && x.Location==dto.Location)),Times.Once);
        }

        [Fact]
        public async Task test_WhenCompanyGroupIsNotFoundInDB_ForUpdate_MethodThrowsException()
        {
            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupUpdateDto();
            dto.Id= 1;
            dto.Name = "Company";
            dto.Location = "Location";
          await  Assert.ThrowsAsync<Exception>(async()=> await companyGroupService.Update(dto));
        }

        [Fact]

        public async Task test_WhenCompanyGroupIsFound_CompanyGroupIsUpdatedWithProperValues()
        {
            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);
            var dto = new CompanyGroupUpdateDto();
            dto.Id = 1;
            dto.Name = "Company";
            dto.Location = "Location";

            var companyGroup = new CompanyGroupEntity("Old","old");

            _companyGroupRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(companyGroup);
           
           await companyGroupService.Update(dto);



            _companyGroupRepoMock.Verify(a => a.Update(It.Is<CompanyGroupEntity>(x => x.Name == dto.Name && x.Location == dto.Location)), Times.Once);
        }

        [Fact]
        public async Task test_WhenCompanyGroupIsFound_ForDelete_MethodDeletesTheEntity()
        {
            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);
            var companyGroup = new CompanyGroupEntity("name","location");
            var dto = new CompanyGroupUpdateDto();
            dto.Id = 1;
            dto.Name = "Name";
            dto.Location = "Location";
            _companyGroupRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(companyGroup);
            await companyGroupService.Delete(companyGroup);

            _companyGroupRepoMock.Verify(a => a.Delete(
        It.Is<CompanyGroupEntity>(x => x == companyGroup)), Times.Once);
        }

        [Fact]
        public async Task test_DeleteMethod_ThrowsException_WhenBranchIdIsNotFound()
        {
            var companyGroupService = new CompanyGroupService(_companyGroupRepoMock.Object);
            var companyGroup = new CompanyGroupEntity("name", "location");

            await Assert.ThrowsAsync<Exception>(async () => await companyGroupService.Delete(companyGroup));
        }
    }
}
