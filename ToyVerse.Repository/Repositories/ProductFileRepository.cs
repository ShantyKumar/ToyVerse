using System.Threading.Tasks;
using ToyVerse.Data.DTOs;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Repository.Repositories
{
    public class ProductFileRepository : IProductFileRepository
    {
        private readonly IDataInfrastructure _data;

        public ProductFileRepository(IDataInfrastructure data)
        {
            _data = data;
        }

        public async Task<int> Create(ProductFileDto dto)
        {
            return await _data.ExecuteScalarAsync<int>(
                StoredProcedures.CreateProductFile,
                new
                {
                    dto.Name,
                    dto.URL,
                    dto.Extensions,
                    dto.FileCategory,
                    dto.PublicId
                });
        }
    }
}
