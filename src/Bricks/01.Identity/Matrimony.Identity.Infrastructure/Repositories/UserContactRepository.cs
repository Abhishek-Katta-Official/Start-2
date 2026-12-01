using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class UserContactRepository(IdentityDbContext context) : IUserContactRepository
{
    public UserContact Add(UserContact contact) => context.UserContacts.Add(contact).Entity;

    public Task<UserContact?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.UserContacts.FirstOrDefaultAsync(contact => contact.Id == id, cancellationToken);

    public Task<UserContact?> FindActiveAsync(ContactType type, string normalizedValue, CancellationToken cancellationToken) =>
        context.UserContacts.FirstOrDefaultAsync(contact => contact.ContactType == type && contact.NormalizedValue == normalizedValue && contact.IsActive, cancellationToken);

    public async Task<IReadOnlyList<UserContact>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.UserContacts.Where(contact => contact.UserId == userId && contact.IsActive).OrderByDescending(contact => contact.IsPrimary).ThenBy(contact => contact.CreatedOn).ToListAsync(cancellationToken);
}
