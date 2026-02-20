using Machado.Data.EntityFramework.Interfaces;
using Machado.Data.EntityFramework.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Machado.Data.EntityFramework.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMachadoDataEntityFramework(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}