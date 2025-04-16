using Company_ERP.Models;
using Company_ERP.Repository;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;

namespace Company_ERP.Services
{
    public class CompanyGroupService : ICompanyGroupService
    {
        private readonly IRepository<CompanyGroup> _groupRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CompanyGroupService(IRepository<CompanyGroup> groupRepo, IUnitOfWork unitOfWork)
        {
            _groupRepo = groupRepo;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<CompanyGroup> GetAll()
        {
            return _unitOfWork.CompanyGroup.GetAll(includeProperties: "Companies");
        }

        public CompanyGroup Get(int id)
        {
            return _groupRepo.Get(x => x.Id == id, "Companies,Companies.Branches");
        }

        public void Add(CompanyGroup cgroup)
        {
            _unitOfWork.CompanyGroup.Add(cgroup);

        }

        public void Delete(int id)
        {
            var group =_unitOfWork.CompanyGroup.Get(x => x.Id == id);
            if (group != null)
            {
                _unitOfWork.CompanyGroup.Remove(group);
                _unitOfWork.CompanyGroup.Save();
            }
        }

        public void SaveChanges()
        {
            _unitOfWork.Save();
        }

        public void Update(CompanyGroup cGroup)
        {
            _unitOfWork.CompanyGroup.Update(cGroup);
            _unitOfWork.Save();
        }


        //public CGroup EditGroup(int id)
        //{
        //    var cGroup = _groupRepo.Edit(x => x.Id == id);
        //    return cGroup;
        //}
    }

}
