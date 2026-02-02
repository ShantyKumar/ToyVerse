using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using System.Threading.Tasks;

namespace ToyVerse.Business.Interfaces
{
    public interface IRoleService
    {
        Task<ApiResponseModel> CreateRole(RoleDto dto);
        Task<ApiResponseModel> GetAllRoles();
        Task<ApiResponseModel> GetRoleById(int id);
        Task<ApiResponseModel> UpdateRole(int id, RoleDto dto);
        Task<ApiResponseModel> DeleteRole(int id);
    }
}
