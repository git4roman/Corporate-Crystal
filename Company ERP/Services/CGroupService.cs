using Company_ERP.Models;
using Company_ERP.Repository;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;

namespace Company_ERP.Services
{
    public class CGroupService : ICGroupService
    {
        private readonly IRepository<CGroup> _groupRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CGroupService(IRepository<CGroup> groupRepo, IUnitOfWork unitOfWork)
        {
            _groupRepo = groupRepo;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<CGroup> GetAll()
        {
            return _unitOfWork.CGroup.GetAll(includeProperties: "Companies");
        }

        public CGroup Get(int id)
        {
            return _groupRepo.Get(x => x.Id == id, "Companies,Companies.Branches");
        }

        public void Add(CGroup cgroup)
        {
            _unitOfWork.CGroup.Add(cgroup);

        }

        public void Delete(int id)
        {
            var group =_unitOfWork.CGroup.Get(x => x.Id == id);
            if (group != null)
            {
                _unitOfWork.CGroup.Remove(group);
                _unitOfWork.CGroup.Save();
            }
        }

        public void SaveChanges()
        {
            _unitOfWork.Save();
        }

        public void Update(CGroup cGroup)
        {
            _unitOfWork.CGroup.Update(cGroup);
            _unitOfWork.Save();
        }


        //public CGroup EditGroup(int id)
        //{
        //    var cGroup = _groupRepo.Edit(x => x.Id == id);
        //    return cGroup;
        //}
    }

}
