using Microsoft.AspNetCore.Http;

namespace ToyVerse.Data.ResponseModels
{
    public class FileUploadRequest
    {
        public IFormFile File { get; set; } = null!;
    }
}
