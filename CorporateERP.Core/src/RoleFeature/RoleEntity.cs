using System.Collections.Generic;
using CorporateERP.Core.src.UserFeature;

namespace CorporateERP.Core.src.RoleFeature
{
    public class RoleEntity
    {
        protected RoleEntity() { }
        public RoleEntity(string name)
        {
            Name = name;
        }        
        public int Id { get; protected set; }
        public string Name { get; set; }
    }
}