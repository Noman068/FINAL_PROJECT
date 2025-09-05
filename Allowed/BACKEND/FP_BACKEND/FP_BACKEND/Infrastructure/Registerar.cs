using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Repositories.Implementations;
using FP_BACKEND.Repositories.Interfaces;
using FP_BACKEND.Services.Implementations;
using FP_BACKEND.Services.Interfaces;
using FP_BACKEND.TokenGenerator;
using Microsoft.Extensions.Configuration;

namespace FP_BACKEND.Infrastructure
{
    public static class Registerar
    {

        public static IServiceCollection Register(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ISqlConnectionFactory>(sp =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                return new SqlConnectionFactory(connectionString!);
            });
            services.AddScoped<TokenService>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            return services;
        }

    }
}
