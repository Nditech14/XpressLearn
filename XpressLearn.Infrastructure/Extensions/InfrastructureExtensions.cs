using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XpressLearn.Core.Interfaces;
using XpressLearn.Infrastructure.Data;
using XpressLearn.Infrastructure.Repositories;
using XpressLearn.Infrastructure.Services.CloudinaryServices;

namespace XpressLearn.Infrastructure.Extensions
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            // ── Connection factory ────────────────────────────────
            var connStr = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddSingleton<IDbConnectionFactory>(_ => new DbConnectionFactory(connStr));

            // ── Repositories ──────────────────────────────────────
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IAttemptRepository, AttemptRepository>();
            services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
        
            // ── Cloudinary ────────────────────────────────────────
            services.Configure<CloudinarySettings>(config.GetSection("Cloudinary"));
            services.AddScoped<ICloudinaryService, CloudinaryService>();

            return services;
        }
    }
}
