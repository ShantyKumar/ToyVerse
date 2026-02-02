using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Business.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponseModel> Create(CategoryDto dto);
        Task<ApiResponseModel> Update(int id, CategoryDto dto);
        Task<ApiResponseModel> Delete(int id);
        Task<ApiResponseModel> GetById(int id);
        Task<ApiResponseModel> GetAll();
    }
}
