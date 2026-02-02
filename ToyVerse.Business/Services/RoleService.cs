using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace ToyVerse.Business.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repository;

        public RoleService(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponseModel> CreateRole(RoleDto dto)
        {
            var response = await _repository.CreateRole(dto);

            if (response > 0)
                return new ApiResponseModel(
                    "Role created successfully.",
                    response,
                    isSuccess: true
                );

            if (response == -1)
                return new ApiResponseModel(
                    "Role already exists.",
                    response,
                    isError: true
                );

            return new ApiResponseModel(
                "Something went wrong while creating the role.",
                response,
                isError: true
            );
        }

        public async Task<ApiResponseModel> GetAllRoles()
        {
            var result = await _repository.GetAllRoles();

            if (result != null && result.Any())
                return new ApiResponseModel(
                    "Roles fetched successfully.",
                    result,
                    isSuccess: true
                );

            return new ApiResponseModel(
                "No roles found.",
                result,
                isError: true
            );
        }

        public async Task<ApiResponseModel> GetRoleById(int id)
        {
            var result = await _repository.GetRoleById(id);

            if (result != null)
                return new ApiResponseModel(
                    "Role fetched successfully.",
                    result,
                    isSuccess: true
                );

            return new ApiResponseModel(
                "Role not found.",
                null,
                isError: true
            );
        }

        public async Task<ApiResponseModel> UpdateRole(int id, RoleDto dto)
        {
            var response = await _repository.UpdateRole(id, dto);

            if (response > 0)
                return new ApiResponseModel(
                    "Role updated successfully.",
                    response,
                    isSuccess: true
                );

            if (response == -1)
                return new ApiResponseModel(
                    "Role not found.",
                    response,
                    isError: true
                );

            return new ApiResponseModel(
                "Something went wrong while updating the role.",
                response,
                isError: true
            );
        }

        public async Task<ApiResponseModel> DeleteRole(int id)
        {
            var response = await _repository.DeleteRole(id);

            if (response > 0)
                return new ApiResponseModel(
                    "Role deleted successfully.",
                    response,
                    isSuccess: true
                );

            if (response == -1)
                return new ApiResponseModel(
                    "Role not found.",
                    response,
                    isError: true
                );

            return new ApiResponseModel(
                "Something went wrong while deleting the role.",
                response,
                isError: true
            );
        }
    }
}
