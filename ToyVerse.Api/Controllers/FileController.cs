using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Api.Controllers
{
    [ApiController]
    [Route("api/file")]
    public class FileController : ControllerBase
    {
        private readonly IFileService _service;

        public FileController(IFileService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] FileUploadRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("File required");

            var imageId = await _service.Upload(request.File, "Product");

            return Ok(new
            {
                Message = "Image uploaded successfully",
                ImageId = imageId
            });
        }
    }
}
