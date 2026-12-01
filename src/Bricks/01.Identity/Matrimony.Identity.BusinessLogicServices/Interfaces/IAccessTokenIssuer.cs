using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IAccessTokenIssuer
{
    AccessToken Issue(UserAccount user, Guid sessionId);
}
