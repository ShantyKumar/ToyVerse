using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ToyVerse.Data.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ImageId { get; set; }   // NOT NULL
        public bool IsActive { get; set; } = true;
    }
}