using Company_ERP.Models;
using Company_ERP.Repository;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;
using Company_ERP.ViewModel.Company;

namespace Company_ERP.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IRepository<Company> _companyRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IRepository<Company> companyRepo, IUnitOfWork unitOfWork)
        {
            _companyRepo = companyRepo;
            _unitOfWork = unitOfWork;
        }

        public void Add(CompanyCreateViewModel companyUpdate)
        {
            var company = new Company
            {
                CompanyGroupId= (int)companyUpdate.CompanyGroupId,
                Name = companyUpdate.Name,
                Location = companyUpdate.Location
            };
            _unitOfWork.Company.Add(company);
            _unitOfWork.Company.Save();
        }

        public void Delete(int id)
        {
            var company =_unitOfWork.Company.Get(x => x.Id == id);
            if (company != null)
            {
                _unitOfWork.Company.Remove(company);
                _unitOfWork.Company.Save();
            }
        }

        public void SaveChanges()
        {
            _unitOfWork.Save();
        }

        public void Update(CompanyUpdateViewModel companyUpdate)
        {
            var company = new Company
            {
                Id = companyUpdate.Id,
                Name = companyUpdate.Name,
                Location = companyUpdate.Location,
                CompanyGroupId = (int)companyUpdate.CompanyGroupId
            };
            _unitOfWork.Company.Update(company);
            _unitOfWork.Save();
        }


        //public Company EditGroup(int id)
        //{
        //    var cGroup = _companyRepo.Edit(x => x.Id == id);
        //    return cGroup;
        //}
    }

}
