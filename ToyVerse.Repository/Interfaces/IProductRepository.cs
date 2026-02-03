using System.Collections.Generic;
using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Repository.Interfaces
{
    public interface IProductRepository
    {
        Task<int> Create(ProductDto dto);
        Task<int> Update(int id, ProductDto dto);
        Task<int> Delete(int id);

        Task<ProductResponseModel?> GetById(int id);
        Task<IEnumerable<ProductResponseModel>> GetAll();
        Task<IEnumerable<ProductResponseModel>> GetByCategory(int categoryId);
    }
}
