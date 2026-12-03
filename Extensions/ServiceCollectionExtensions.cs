using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration) =>
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("Default")));

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<TokenService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = TokenService.Issuer,
                ValidAudience = TokenService.Issuer,
                IssuerSigningKey = TokenService.SigningKey(configuration),
                NameClaimType = "name",
                RoleClaimType = "role"
            };
        });
        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration) =>
        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod()));

    public static IServiceCollection AddApplicationServices(this IServiceCollection services) => services
        .AddScoped<AuthService>()
        .AddScoped<CategoryService>()
        .AddScoped<ItemService>()
        .AddScoped<ReviewService>()
        .AddScoped<BannerService>()
        .AddScoped<OrderService>()
        .AddScoped<CustomerService>()
        .AddScoped<DashboardService>();

    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)))
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory =
                _ => new BadRequestObjectResult(new ErrorResponse("Dados inválidos na requisição.")));
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddProblemDetails();
        return services;
    }
}
