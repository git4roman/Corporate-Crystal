using Company_ERP.Data;
using Company_ERP.Models;
using Company_ERP.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace Company_ERP.Services
{
    public class RoleService: IRoleService
    {
        private readonly AppDbContext _context;

        public RoleService(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<Role>> GetRolesAsync()
        //{
        //    return await _context.Roles.ToListAsync();
        //}
    }
}
