using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;

namespace ToyVerse.Api.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto)
            => Ok(await _service.Create(dto));

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryDto dto)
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
    }
}
