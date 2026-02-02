using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ToyVerse.Repository.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDataInfrastructure _dataInfrastructure;

        public RoleRepository(IDataInfrastructure dataInfrastructure)
        {
            _dataInfrastructure = dataInfrastructure;
        }

        public async Task<IEnumerable<RoleResponseModel>> GetAllRoles()
        {
            var response = await _dataInfrastructure
                .QueryAsync<RoleResponseModel>(
                    StoredProcedures.GetAllRoles,
                    null
                );

            return response;
        }

        public async Task<RoleResponseModel?> GetRoleById(int id)
        {
            var response = await _dataInfrastructure
                .QueryFirstOrDefaultAsync<RoleResponseModel>(
                    StoredProcedures.GetRoleById,
                    new { Id = id }
                );

            return response;
        }

        public async Task<int> CreateRole(RoleDto dto)
        {
            var response = await _dataInfrastructure
                .ExecuteScalarAsync<int>(
                    StoredProcedures.CreateRole,
                    new
                    {
                        dto.Name,
                        dto.Code
                    }
                );

            return response;
        }

        public async Task<int> UpdateRole(int id, RoleDto dto)
        {
            var response = await _dataInfrastructure
                .ExecuteScalarAsync<int>(
                    StoredProcedures.UpdateRole,
                    new
                    {
                        Id = id,
                        dto.Name,
                        dto.Code
                    }
                );

            return response;
        }

        public async Task<int> DeleteRole(int id)
        {
            var response = await _dataInfrastructure
                .ExecuteScalarAsync<int>(
                    StoredProcedures.DeleteRole,
                    new { Id = id }
                );

            return response;
        }
    }
}
