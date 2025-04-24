using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.Dto.Company;
using CorporateERP.Core.src.Entities;
using CorporateERP.Core.src.Services;
using Moq;
using Xunit;

namespace CorporateERP.Core.test
{
    public class CompanyServiceTest
    {
        private readonly Mock<ICompanyRepository> _companyRepoMock = new();

        [Fact]
        public async Task test_GetAll_ReturnsAllCompanies()
        {
            var expectedCompanies = new List<CompanyEntity>
            {
                new CompanyEntity("Company A", "Location A", 1),
                new CompanyEntity("Company B", "Location B", 2),
            };

            _companyRepoMock.Setup(repo => repo.GetAll()).ReturnsAsync(expectedCompanies);

            var companyService = new CompanyService(_companyRepoMock.Object);

            var result = await companyService.GetAll();

            Assert.Equal(expectedCompanies.Count, result.Count);
            Assert.Equal(expectedCompanies, result);
        }


        [Fact]
        public async Task test_GetById_ReturnsCompany_WhenCompanyExists()
        {
            var expectedCompany = new CompanyEntity("Company A", "Location A", 1);

            _companyRepoMock.Setup(repo => repo.GetById(It.IsAny<int>())).ReturnsAsync(expectedCompany);

            var companyService = new CompanyService(_companyRepoMock.Object);

            var result = await companyService.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(expectedCompany, result);
        }


        [Fact]
        public async Task test_AddMethod_AddsCopanyGroupWithProperValues()
        {
            var companyService = new CompanyService(_companyRepoMock.Object);
            var dto = new CompanyCreateDto();
            dto.Name = "Company";
            dto.Location = "Location";
            await companyService.Add(dto);

            _companyRepoMock.Verify(a=>a.Add(It.Is<CompanyEntity>(x=>x.Name==dto.Name && x.Location==dto.Location)),Times.Once);

        }

        [Fact]
        public async Task test_UpdateMethod_WhenCompanyIsUpdated_UpdatesTheValues()
        {
            var companyService = new CompanyService(_companyRepoMock.Object);
            var dto = new CompanyUpdateDto();
            dto.Id = 1;
            dto.Name = "Company";
            dto.Location = "Location";
            var existing = new CompanyEntity("OldName", "OldLocation",1);

            _companyRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(existing);

            await companyService.Update(dto);

            _companyRepoMock.Verify(a =>
                a.Update(It.Is<CompanyEntity>(x => x.Name == dto.Name && x.Location == dto.Location)),Times.Once);

        }

        [Fact]
        public async Task test_UpdateMethod_ThrowsException_WhenCompanyIdIsNotFound()
        {
            var companyService = new CompanyService(_companyRepoMock.Object);
            var dto = new CompanyUpdateDto();
            dto.Id = 1;
            dto.Name = "Company";
            dto.Location = "Location";
            await Assert.ThrowsAsync<Exception>(async () => await companyService.Update(dto));
        }

        [Fact]
        public async Task test_DeleteMethod_CompanyIsDeletedWithId()
        {

            var companyService = new CompanyService(_companyRepoMock.Object);
            var dto = new CompanyUpdateDto();
            dto.Id = 1;
            dto.Name = "Company";
            dto.Location = "Location";
            var existing = new CompanyEntity("OldName", "OldLocation", 1);


            _companyRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(existing);

            await companyService.Delete(dto.Id);

            _companyRepoMock.Verify(a=>a.Delete(It.Is<CompanyEntity>(x=>x==existing)),Times.Once);
        }

        [Fact]
        public async Task test_DeleteMethod_MethodThrowsExceptionDueToIdNotFound()
        {
            var companyService = new CompanyService(_companyRepoMock.Object);
            var entity = new CompanyEntity("Company","Location",1);
            await Assert.ThrowsAsync<Exception>(async () => await companyService.Delete(entity.Id));
        }
    }
}
