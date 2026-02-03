using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Business.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponseModel> Create(ProductDto dto);
        Task<ApiResponseModel> Update(int id, ProductDto dto);
        Task<ApiResponseModel> Delete(int id);

        Task<ApiResponseModel> GetById(int id);
        Task<ApiResponseModel> GetAll();
        Task<ApiResponseModel> GetByCategory(int categoryId);
    }
}
