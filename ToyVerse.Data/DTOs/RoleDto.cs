using System;

namespace ToyVerse.Data.DTOs
{
    public class RoleDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
