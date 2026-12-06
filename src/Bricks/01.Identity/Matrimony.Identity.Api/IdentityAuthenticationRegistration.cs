using System.Text;
using Matrimony.Identity.Api.Authorization;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Matrimony.Identity.Api;

public static class IdentityAuthenticationRegistration
{
    public static IServiceCollection AddIdentityAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => ConfigureBearer(options, settings));
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>().AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>().AddScoped<IAuthorizationHandler, MemberAccessAuthorizationHandler>();
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(AuthorizationPolicies.SignedIn, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(AuthorizationPolicies.Staff, policy => policy.RequireRole(MatrimonyRoles.Staff))
            .AddPolicy(AuthorizationPolicies.PlatformAdmin, policy => policy.RequireRole(MatrimonyRoles.PlatformAdmin))
            .AddPolicy(AuthorizationPolicies.Supervisor, policy => policy.RequireRole(MatrimonyRoles.Supervisors));
        return services;
    }

    private static void ConfigureBearer(JwtBearerOptions options, JwtOptions settings)
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            NameClaimType = ClaimsPrincipalReader.UserIdClaim,
            RoleClaimType = ClaimsPrincipalReader.RoleClaim,
            ClockSkew = TimeSpan.FromSeconds(30),
        };
        options.Events = new JwtBearerEvents { OnTokenValidated = SessionTokenValidation.ValidateAsync };
    }
}
