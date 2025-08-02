using System.Text;
using MassTransit;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OrderSystem.Context;
using OrderSystem.Models;
using OrderSystem.Repositories;
using OrderSystem.Repositories.Interfaces;
using OrderSystem.Services;
using OrderSystem.Services.Interfaces;

namespace OrderSystem;

public class Startup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
        
        var jwtSecretToken = Environment.GetEnvironmentVariable("JWT_SECRET_TOKEN");
        
        services.AddDbContext<AppDatabaseContext>(options => options.UseNpgsql(connectionString));
        
        services.AddAuthorization();
        
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = false;
            });
        
        services.AddOpenApi();
        
        services.AddAuthorization();
        
        services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
        });
        
        services
            .AddAuthentication("Bearer")
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = Environment.GetEnvironmentVariable("JWT_VALID_ISSUER"),
                    ValidAudience = Environment.GetEnvironmentVariable("JWT_VALID_AUDIENCE"),
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSecretToken!)
                    ),
                };
            });
        
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
            });
        
        services.AddIdentity<User, IdentityRole>(options =>
            {
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = false;
                
                options.User.RequireUniqueEmail = true; 
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDatabaseContext>()
            .AddDefaultTokenProviders();
        
        var redisConnection = Environment.GetEnvironmentVariable("REDIS_HOST");

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
        });
        
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                var host = Environment.GetEnvironmentVariable("RABBITMQ_HOST");
                var virtualHost = Environment.GetEnvironmentVariable("RABBITMQ_VIRTUALHOST");
                var user = Environment.GetEnvironmentVariable("RABBITMQ_USER");
                var password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD");
                
                cfg.Host(host, virtualHost, h => {
                    h.Username(user!);
                    h.Password(password!);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryService, CategoryService>();
    }

    public void Configure(IApplicationBuilder app)
    {
        
    }
}