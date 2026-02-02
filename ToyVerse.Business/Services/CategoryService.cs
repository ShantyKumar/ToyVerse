using System.Linq;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<ApiResponseModel> Create(CategoryDto dto)
        {
            var result = await _repo.Create(dto);

            if (result > 0)
                return new ApiResponseModel("Category created successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Category already exists.", null, true);

            return new ApiResponseModel("Failed to create category.", null, false, true);
        }

        public async Task<ApiResponseModel> Update(int id, CategoryDto dto)
        {
            var result = await _repo.Update(id, dto);

            if (result > 0)
                return new ApiResponseModel("Category updated successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Category not found.", null, true);

            return new ApiResponseModel("Failed to update category.", null, false, true);
        }

        public async Task<ApiResponseModel> Delete(int id)
        {
            var result = await _repo.Delete(id);

            if (result > 0)
                return new ApiResponseModel("Category deleted successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Category not found.", null, true);

            return new ApiResponseModel("Failed to delete category.", null, false, true);
        }

        public async Task<ApiResponseModel> GetById(int id)
        {
            var data = await _repo.GetById(id);

            if (data != null)
                return new ApiResponseModel("Category fetched successfully.", data, true);

            return new ApiResponseModel("Category not found.", null, true);
        }

        public async Task<ApiResponseModel> GetAll()
        {
            var data = await _repo.GetAll();

            if (data != null && data.Any())
                return new ApiResponseModel("Categories fetched successfully.", data, true);

            return new ApiResponseModel("No categories found.", data, true);
        }
    }
}
