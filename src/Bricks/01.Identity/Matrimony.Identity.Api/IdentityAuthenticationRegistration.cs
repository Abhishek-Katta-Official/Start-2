using System.Text;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Matrimony.Identity.Api;

public static class IdentityAuthenticationRegistration
{
    public static IServiceCollection AddIdentityAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                    NameClaimType = ClaimsPrincipalReader.UserIdClaim,
                    RoleClaimType = ClaimsPrincipalReader.RoleClaim,
                    ClockSkew = TimeSpan.FromMinutes(1),
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.SignedIn, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(AuthorizationPolicies.Staff, policy => policy.RequireRole(MatrimonyRoles.Staff))
            .AddPolicy(AuthorizationPolicies.PlatformAdmin, policy => policy.RequireRole(MatrimonyRoles.PlatformAdmin))
            .AddPolicy(AuthorizationPolicies.Supervisor, policy => policy.RequireRole(MatrimonyRoles.Supervisors));

        return services;
    }
}
