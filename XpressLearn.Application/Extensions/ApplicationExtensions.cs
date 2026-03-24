using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Application.Mappings;
using XpressLearn.Application.Services;
using XpressLearn.Core.Interfaces;

namespace XpressLearn.Application.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // ── AutoMapper ────────────────────────────────────────
            services.AddAutoMapper(typeof(MappingProfile));

            // ── Services ──────────────────────────────────────────
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IAttemptService, AttemptService>();
            services.AddScoped<IAnalyticsService, AnalyticsService>();

            return services;
        }
    }
}
