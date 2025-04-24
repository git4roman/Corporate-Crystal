using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using Moq;
using Xunit;

namespace CorporateERP.Core.test
{
    public class BranchServiceTest
    {
        private readonly Mock<IBranchRepository> _branchRepoMock = new();

        [Fact]
        public async Task test_GetAll_ReturnsAllBranches()
        {
            var expectedBranches = new List<BranchEntity>
            {
                new BranchEntity("Branch A", "Location A", 1),
                new BranchEntity("Branch B", "Location B", 2),
            };

            _branchRepoMock.Setup(repo => repo.GetAll()).ReturnsAsync(expectedBranches);

            var branchService = new BranchService(_branchRepoMock.Object);

            var result = await branchService.GetAll();

            Assert.Equal(expectedBranches.Count, result.Count);
            Assert.Equal(expectedBranches, result);
        }

        [Fact]
        public async Task test_GetById_ReturnsBranch_WhenBranchExists()
        {
            var expectedBranch = new BranchEntity("Branch A", "Location A", 1);

            _branchRepoMock.Setup(repo => repo.GetById(It.IsAny<int>())).ReturnsAsync(expectedBranch);

            var branchService = new BranchService(_branchRepoMock.Object);

            var result = await branchService.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(expectedBranch, result);
        }


        [Fact]
        public async Task test_AddMethod_AddsBranchWithProperValues()
        {
            var branchService = new BranchService(_branchRepoMock.Object);
            var dto = new BranchCreateDto
            {
                Name = "Branch",
                Location = "Location",
                CompanyId = 1
            };

            await branchService.Add(dto);

            _branchRepoMock.Verify(a =>
                a.Add(It.Is<BranchEntity>(x =>
                    x.Name == dto.Name && x.Location == dto.Location && x.CompanyId == dto.CompanyId)),
                Times.Once);
        }

        [Fact]
        public async Task test_UpdateMethod_WhenBranchIsUpdated_UpdatesTheValues()
        {
            var branchService = new BranchService(_branchRepoMock.Object);
            var dto = new BranchUpdateDto
            {
                Id = 1,
                Name = "Branch",
                Location = "Location",
                CompanyId = 2
            };
            var existing = new BranchEntity("OldBranch", "OldLocation", 1);

            _branchRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(existing);

            await branchService.Update(dto);

            _branchRepoMock.Verify(a =>
                a.Update(It.Is<BranchEntity>(x =>
                    x.Name == dto.Name &&
                    x.Location == dto.Location &&
                    x.CompanyId == dto.CompanyId)),
                Times.Once);
        }

        [Fact]
        public async Task test_UpdateMethod_ThrowsException_WhenBranchIdIsNotFound()
        {
            var branchService = new BranchService(_branchRepoMock.Object);
            var dto = new BranchUpdateDto
            {
                Id = 1,
                Name = "Branch",
                Location = "Location",
                CompanyId = 1
            };

            await Assert.ThrowsAsync<Exception>(async () => await branchService.Update(dto));
        }

        [Fact]
        public async Task test_DeleteMethod_BranchIsDeletedWithId()
        {
            var branchService = new BranchService(_branchRepoMock.Object);
            var existing = new BranchEntity("OldBranch", "OldLocation", 1);

            _branchRepoMock.Setup(a => a.GetById(It.IsAny<int>())).ReturnsAsync(existing);

            await branchService.Delete(existing.Id);

            _branchRepoMock.Verify(a => a.Delete(It.Is<BranchEntity>(x => x == existing)), Times.Once);
        }

        [Fact]
        public async Task test_DeleteMethod_ThrowsException_WhenBranchIdIsNotFound()
        {
            var branchService = new BranchService(_branchRepoMock.Object);

            await Assert.ThrowsAsync<Exception>(async () => await branchService.Delete(999));
        }

    }
}
