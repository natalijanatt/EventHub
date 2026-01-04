using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Repositories.Users;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<AppUser?> GetByIdAsync(Guid id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public Task<AppUser?> GetByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLower();
        return _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalized);
    }

    public async Task AddAsync(AppUser user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }
}
