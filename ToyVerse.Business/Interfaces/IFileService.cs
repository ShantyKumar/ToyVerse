using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ToyVerse.Business.Interfaces
{
    public interface IFileService
    {
        Task<int> Upload(IFormFile file, string fileCategory);
    }
}
