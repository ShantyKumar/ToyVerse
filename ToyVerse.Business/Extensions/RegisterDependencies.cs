using Microsoft.Extensions.DependencyInjection;
using ToyVerse.Business.Interfaces;
using ToyVerse.Business.Services;
using ToyVerse.Repository.Interfaces;
using ToyVerse.Repository.Repositories;

namespace ToyVerse.Business.Extensions
{
    public static class RegisterDependencies
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IDataInfrastructure, DataInfrastructure>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IProductFileRepository, ProductFileRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }

        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IFileService, CloudinaryFileService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            return services;
        }
    }
}
