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

            return services;
        }

        public static IServiceCollection RegisterServices( this IServiceCollection services)
        {
            services.AddScoped<IRoleService, RoleService>();

            return services;
        }
    }
}
