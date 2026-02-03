using System.Linq;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<ApiResponseModel> Create(ProductDto dto)
        {
            var result = await _repo.Create(dto);

            if (result > 0)
                return new ApiResponseModel("Product created successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Product already exists.", null, true);

            return new ApiResponseModel("Failed to create product.", null, false, true);
        }

        public async Task<ApiResponseModel> Update(int id, ProductDto dto)
        {
            var result = await _repo.Update(id, dto);

            if (result > 0)
                return new ApiResponseModel("Product updated successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Product not found.", null, true);

            return new ApiResponseModel("Failed to update product.", null, false, true);
        }

        public async Task<ApiResponseModel> Delete(int id)
        {
            var result = await _repo.Delete(id);

            if (result > 0)
                return new ApiResponseModel("Product deleted successfully.", result, true);

            if (result == -1)
                return new ApiResponseModel("Product not found.", null, true);

            return new ApiResponseModel("Failed to delete product.", null, false, true);
        }

        public async Task<ApiResponseModel> GetById(int id)
        {
            var data = await _repo.GetById(id);

            if (data != null)
                return new ApiResponseModel("Product fetched successfully.", data, true);

            return new ApiResponseModel("Product not found.", null, true);
        }

        public async Task<ApiResponseModel> GetAll()
        {
            var data = await _repo.GetAll();

            if (data != null && data.Any())
                return new ApiResponseModel("Products fetched successfully.", data, true);

            return new ApiResponseModel("No products found.", data, true);
        }

        public async Task<ApiResponseModel> GetByCategory(int categoryId)
        {
            var data = await _repo.GetByCategory(categoryId);

            if (data != null && data.Any())
                return new ApiResponseModel("Products fetched successfully.", data, true);

            return new ApiResponseModel("No products found.", data, true);
        }
    }
}
