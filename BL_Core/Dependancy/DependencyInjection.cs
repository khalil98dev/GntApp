
using BL_Core.Common.Authentification;
using BL_Core.Common.Services;
using BL_Core.Repository;
using BL_Core.Services.Authentification;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using BL_Core;

namespace GntDC.Application.DependencyInjection
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddDependancies(this IServiceCollection services)
        {
            services.AddScoped<IAuthentificationService, AuthentificationService>();

            return services;
        }
        public static IServiceCollection AddInfrastructures(this IServiceCollection services,
                                                            ConfigurationManager configurationManager)
        {

            services.Configure<JwtSettings>(configurationManager.GetSection(JwtSettings.SectionName));
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddAuth(configurationManager);

            //services.AddDbContext<ApplicationDbContext>(options =>
            //options.UseSqlServer(configurationManager.GetConnectionString("DefaultConnection")));
            services.Configure<ImagesDirectoryOptions>(configurationManager.GetSection("ImagesDirectory"));
            return services;
        }


        public static IServiceCollection AddAuth(this IServiceCollection services,
                                               ConfigurationManager configurationManager)
        {
            var jwtSettings = new JwtSettings();
            configurationManager.Bind(JwtSettings.SectionName, jwtSettings);

            services.Configure<JwtSettings>(configurationManager.GetSection(JwtSettings.SectionName));
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

            services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = false, // Set to true if you want to validate audience
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        // ValidAudience = jwtSettings.Audience, // Uncomment if you have audience validation
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                        ClockSkew = TimeSpan.Zero // Remove delay of token when expire
                    };
                });

            return services;
        }

    }
}
