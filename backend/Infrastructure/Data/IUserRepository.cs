using Backend.Core.Domain.Entities;

namespace Backend.Infrastructure.Data;

public interface IUserRepository
{
    bool UsernameExists(string username);
    bool TryGetByUsername(string username, out AppUser? user);
    bool TryGetById(Guid id, out AppUser? user);
    bool Add(AppUser user);
    IReadOnlyCollection<AppUser> GetAll();
}
