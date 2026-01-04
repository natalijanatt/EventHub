using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Repositories.Users;

public interface IUserRepository
{
    Task<AppUser?> GetByIdAsync(Guid id);
    Task<AppUser?> GetByEmailAsync(string email);
    Task AddAsync(AppUser user);
}
