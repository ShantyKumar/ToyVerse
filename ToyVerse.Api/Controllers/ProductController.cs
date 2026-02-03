using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;

namespace ToyVerse.Api.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
            => Ok(await _service.Create(dto));

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
            => Ok(await _service.Update(id, dto));

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.Delete(id));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetById(id));

        [HttpGet("list")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAll());

        [HttpGet("by-category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
            => Ok(await _service.GetByCategory(categoryId));
    }
}
