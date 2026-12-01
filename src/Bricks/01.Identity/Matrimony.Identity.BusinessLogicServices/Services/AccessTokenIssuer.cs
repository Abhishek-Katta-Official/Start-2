using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Models.ValueObjects;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class AccessTokenIssuer(IOptions<JwtOptions> options, IOptions<IdentityPolicyOptions> policy, TimeProvider timeProvider) : IAccessTokenIssuer
{
    public AccessToken Issue(UserAccount user, Guid sessionId)
    {
        var descriptor = TokenDescriptorFactory.Create(user, sessionId, options.Value, policy.Value.AccessTokenMinutes, timeProvider.GetUtcNow());
        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), new DateTimeOffset(descriptor.Expires!.Value));
    }
}
