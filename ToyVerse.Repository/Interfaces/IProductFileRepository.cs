using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToyVerse.Data.DTOs;

namespace ToyVerse.Repository.Interfaces
{
    public interface IProductFileRepository
    {
        Task<int> Create(ProductFileDto dto);
    }
}
