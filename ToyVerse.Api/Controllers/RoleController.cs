using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;
using ToyVerse.Data.ResponseModels;

namespace ToyVerse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _service;
        private readonly ILogger<RoleController> _logger;

        public RoleController(
            IRoleService service,
            ILogger<RoleController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Create a new role
        /// </summary>
        [HttpPost("create")]
        [ProducesResponseType(typeof(ApiResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto dto)
        {
            _logger.LogInformation(
                "Create role request received. Name: {Name}, Code: {Code}",
                dto.Name,
                dto.Code
            );

            var response = await _service.CreateRole(dto);

            if (response.IsSuccess)
                _logger.LogInformation("Role created successfully.");
            else
                _logger.LogWarning("Role creation failed. Reason: {Message}", response.Message);

            return Ok(response);
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        [HttpGet("list")]
        [ProducesResponseType(typeof(ApiResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllRoles()
        {
            _logger.LogInformation("Fetching all roles.");

            var response = await _service.GetAllRoles();

            if (!response.IsSuccess)
                _logger.LogWarning("No roles found.");

            return Ok(response);
        }

        /// <summary>
        /// Get role by id
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRoleById(int id)
        {
            _logger.LogInformation("Fetching role with Id: {Id}", id);

            var response = await _service.GetRoleById(id);

            if (!response.IsSuccess)
                _logger.LogWarning("Role not found for Id: {Id}", id);

            return Ok(response);
        }

        /// <summary>
        /// Update role
        /// </summary>
        [HttpPut("update/{id:int}")]
        [ProducesResponseType(typeof(ApiResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto dto)
        {
            _logger.LogInformation(
                "Update role request received. Id: {Id}, Name: {Name}",
                id,
                dto.Name
            );

            var response = await _service.UpdateRole(id, dto);

            if (response.IsSuccess)
                _logger.LogInformation("Role updated successfully. Id: {Id}", id);
            else
                _logger.LogWarning("Role update failed. Id: {Id}", id);

            return Ok(response);
        }

        /// <summary>
        /// Delete role (soft delete)
        /// </summary>
        [HttpDelete("delete/{id:int}")]
        [ProducesResponseType(typeof(ApiResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteRole(int id)
        {
            _logger.LogInformation("Delete role request received. Id: {Id}", id);

            var response = await _service.DeleteRole(id);

            if (response.IsSuccess)
                _logger.LogInformation("Role deleted successfully. Id: {Id}", id);
            else
                _logger.LogWarning("Role delete failed. Id: {Id}", id);

            return Ok(response);
        }
    }
}
