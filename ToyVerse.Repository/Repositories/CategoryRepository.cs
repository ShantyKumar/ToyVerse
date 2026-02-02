using System.Collections.Generic;
using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Repository.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDataInfrastructure _data;

        public CategoryRepository(IDataInfrastructure data)
        {
            _data = data;
        }

        public async Task<int> Create(CategoryDto dto)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.CreateCategory,
                new
                {
                    dto.Name,
                    dto.Description,
                    dto.ImageId
                });
        }

        public async Task<int> Update(int id, CategoryDto dto)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.UpdateCategory,
                new
                {
                    Id = id,
                    dto.Name,
                    dto.Description,
                    dto.ImageId,
                    dto.IsActive
                });
        }

        public async Task<int> Delete(int id)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.DeleteCategory,
                new { Id = id });
        }

        public async Task<CategoryResponseModel?> GetById(int id)
        {
            return await _data.QueryFirstOrDefaultAsync<CategoryResponseModel>(
                StoredProcedures.GetCategoryById,
                new { Id = id });
        }

        public async Task<IEnumerable<CategoryResponseModel>> GetAll()
        {
            return await _data.QueryAsync<CategoryResponseModel>(
                StoredProcedures.GetAllCategories,
                null);
        }
    }
}
