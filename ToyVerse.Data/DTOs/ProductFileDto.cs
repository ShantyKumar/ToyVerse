using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyVerse.Data.DTOs
{
    public class ProductFileDto
    {
        public string Name { get; set; } = string.Empty;
        public string URL { get; set; } = string.Empty;
        public string Extensions { get; set; } = string.Empty;
        public string FileCategory { get; set; } = string.Empty;
        public string? PublicId { get; set; }
    }
}