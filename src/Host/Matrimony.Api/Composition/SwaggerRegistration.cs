using Microsoft.OpenApi;

namespace Matrimony.Api.Composition;

public static class SwaggerRegistration
{
    public const string BearerScheme = "Bearer";

    public static IServiceCollection AddMatrimonySwagger(this IServiceCollection services) =>
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Matrimony API", Version = "v1", Description = "REST API of the Matrimony platform bricks and systems." });
            options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", Description = "Access token from /api/identity/otp/verify or /api/identity/login." });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(BearerScheme, document)] = [] });
        });
}
