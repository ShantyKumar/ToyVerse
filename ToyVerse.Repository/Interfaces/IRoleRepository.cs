using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ToyVerse.Repository.Interfaces
{
    public interface IRoleRepository
    {
        
        Task<IEnumerable<RoleResponseModel>> GetAllRoles();
        Task<RoleResponseModel?> GetRoleById(int id);
        Task<int> CreateRole(RoleDto dto);
        Task<int> UpdateRole(int id, RoleDto dto);
        Task<int> DeleteRole(int id);
    }
}
