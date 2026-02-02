using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;
using ToyVerse.Business.Helpers;
using ToyVerse.Business.Interfaces;
using ToyVerse.Data.DTOs;
using ToyVerse.Repository.Interfaces;

namespace ToyVerse.Business.Services
{
    public class CloudinaryFileService : IFileService
    {
        private readonly Cloudinary _cloudinary;
        private readonly IProductFileRepository _repo;

        public CloudinaryFileService(
            IOptions<CloudinarySettings> settings,
            IProductFileRepository repo)
        {
            var acc = new Account(
                settings.Value.CloudName,
                settings.Value.ApiKey,
                settings.Value.ApiSecret
            );

            _cloudinary = new Cloudinary(acc);
            _repo = repo;
        }

        public async Task<int> Upload(IFormFile file, string fileCategory)
        {
            var upload = await _cloudinary.UploadAsync(
                new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    Folder = $"ToyVerse/{fileCategory}"
                });

            var dto = new ProductFileDto
            {
                Name = file.FileName,
                URL = upload.SecureUrl.AbsoluteUri,
                Extensions = Path.GetExtension(file.FileName),
                FileCategory = fileCategory,
                PublicId = upload.PublicId
            };

            return await _repo.Create(dto);
        }
    }
}
