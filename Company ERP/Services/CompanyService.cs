using Company_ERP.Models;
using Company_ERP.Repository;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;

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

        public IEnumerable<Company> GetAll(int id)
        {
            return _unitOfWork.Company.GetAll(c=>c.CompanyGroupId==id,includeProperties: "Branches");
        }

        public Company Get(int id)
        {
            return _companyRepo.Get(x => x.Id == id);
        }

        public void Add(Company company)
        {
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

        public void Update(Company company)
        {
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
