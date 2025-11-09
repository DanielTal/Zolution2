namespace Zolution2.Infrastructure
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Zolution2.Application.Interfaces;
    using Zolution2.Infrastructure.Persistence;
    using Zolution2.Infrastructure.Repositories;

    public static class DependencyInjection
    {
        // This method takes configuration (for the connection string) and the service collection
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var s1 = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<YuvalEducationprodContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            return services;
        }
    }
}