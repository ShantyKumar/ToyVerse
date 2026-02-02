using System.Collections.Generic;
using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Repository.Interfaces
{
    public interface ICategoryRepository
    {
        Task<int> Create(CategoryDto dto);
        Task<int> Update(int id, CategoryDto dto);
        Task<int> Delete(int id);
        Task<CategoryResponseModel?> GetById(int id);
        Task<IEnumerable<CategoryResponseModel>> GetAll();
    }
}
