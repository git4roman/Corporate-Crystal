using Company_ERP.Models;

namespace Company_ERP.Repository.IRepository
{
    public interface ICGroupRepository: IRepository<CGroup>
    {
        void Update(CGroup cGroup);
    }
}
