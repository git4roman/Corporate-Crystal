    using Company_ERP.Models;
    using Company_ERP.Repository;
    using Company_ERP.Repository.IRepository;
    using Company_ERP.Services.IServices;
    using Company_ERP.ViewModel.CompanyGroup;
using Microsoft.AspNetCore.Mvc;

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
                return _unitOfWork.CompanyGroup.GetAll();
            }

            public CompanyGroup Get(int id)
            {
                return _groupRepo.Get(x => x.Id == id);
            }

            public void Add(CompanyGroupCreateViewModel companyGroupCreate)
            {
                var cgroup = new CompanyGroup
                {
                    Name= companyGroupCreate.Name,
                    Location= companyGroupCreate.Location
                };
                _unitOfWork.CompanyGroup.Add(cgroup);
                _unitOfWork.Save();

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

            public void Update(CompanyGroupUpdateViewModel companyGroupUpdate)
            {
            var updatedCompanyGroup = new CompanyGroup
            {
                Id = companyGroupUpdate.Id,
                Name = companyGroupUpdate.Name,
                Location = companyGroupUpdate.Location
            };
                   _unitOfWork.CompanyGroup.Update(updatedCompanyGroup);
                _unitOfWork.Save();
            }


        //public CGroup EditGroup(int id)
        //{
        //    var cGroup = _groupRepo.Edit(x => x.Id == id);
        //    return cGroup;
        //}
    }

}
