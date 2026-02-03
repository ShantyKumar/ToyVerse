using System.Collections.Generic;
using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Repository.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDataInfrastructure _data;

        public ProductRepository(IDataInfrastructure data)
        {
            _data = data;
        }

        public async Task<int> Create(ProductDto dto)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.CreateProduct,
                new
                {
                    dto.Name,
                    dto.Description,
                    dto.Price,
                    dto.StockQuantity,
                    dto.CategoryId,
                    dto.ImageId
                });
        }

        public async Task<int> Update(int id, ProductDto dto)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.UpdateProduct,
                new
                {
                    Id = id,
                    dto.Name,
                    dto.Description,
                    dto.Price,
                    dto.StockQuantity,
                    dto.CategoryId,
                    dto.ImageId,
                    dto.IsActive
                });
        }

        public async Task<int> Delete(int id)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.DeleteProduct,
                new { Id = id });
        }

        public async Task<ProductResponseModel?> GetById(int id)
        {
            return await _data.QueryFirstOrDefaultAsync<ProductResponseModel>(
                StoredProcedures.GetProductById,
                new { Id = id });
        }

        public async Task<IEnumerable<ProductResponseModel>> GetAll()
        {
            return await _data.QueryAsync<ProductResponseModel>(
                StoredProcedures.GetAllProducts,
                null);
        }

        public async Task<IEnumerable<ProductResponseModel>> GetByCategory(int categoryId)
        {
            return await _data.QueryAsync<ProductResponseModel>(
                StoredProcedures.GetProductsByCategory,
                new { CategoryId = categoryId });
        }
    }
}
