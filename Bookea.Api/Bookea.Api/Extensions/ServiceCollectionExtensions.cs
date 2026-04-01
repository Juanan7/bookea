using System.Text;
using Bookea.Application.Services;
using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;
using Bookea.Infrastructure.Data;
using Bookea.Infrastructure.ExternalApis;
using Bookea.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Bookea.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookeaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Repositories
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IUserBookRepository, UserBookRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IUserFollowRepository, UserFollowRepository>();
        services.AddScoped<IReadingChallengeRepository, ReadingChallengeRepository>();
        services.AddScoped<IBadgeRepository, BadgeRepository>();
        services.AddScoped<IRecommendationRepository, RecommendationRepository>();
        services.AddScoped<IReadingStatsRepository, ReadingStatsRepository>();

        // External API
        services.AddHttpClient<IExternalBookApiService, GoogleBooksApiService>(client =>
        {
            var baseUrl = configuration["ExternalApis:GoogleBooks:BaseUrl"]
                ?? "https://www.googleapis.com/books/v1/";
            client.BaseAddress = new Uri(baseUrl);
        });

        return services;
    }

    public static IServiceCollection AddBookeaApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IUserBookService, UserBookService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<IChallengeService, ChallengeService>();
        services.AddScoped<IBadgeService, BadgeService>();
        services.AddScoped<IRecommendationService, RecommendationService>();
        services.AddScoped<IReadingStatsService, ReadingStatsService>();

        return services;
    }

    public static IServiceCollection AddBookeaIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BookeaIdentityDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Bookea")));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<BookeaIdentityDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }

    public static IServiceCollection AddBookeaJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        return services;
    }

    public static IServiceCollection AddBookeaSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Bookea API", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
