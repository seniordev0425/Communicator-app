using System.Collections.Concurrent;
using Backend.Core.Domain.Entities;

namespace Backend.Infrastructure.Data;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, AppUser> _byUsername = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<Guid, AppUser> _byId = new();

    /// <summary>
    /// Checks whether a username already exists (case-insensitive).
    /// </summary>
    public bool UsernameExists(string username) => _byUsername.ContainsKey(username);

    /// <summary>
    /// Retrieves a user by username.
    /// </summary>
    public bool TryGetByUsername(string username, out AppUser? user)
    {
        var found = _byUsername.TryGetValue(username, out var value);
        user = value;
        return found;
    }

    /// <summary>
    /// Retrieves a user by user id.
    /// </summary>
    public bool TryGetById(Guid id, out AppUser? user)
    {
        var found = _byId.TryGetValue(id, out var value);
        user = value;
        return found;
    }

    /// <summary>
    /// Adds a user when username is unique.
    /// </summary>
    public bool Add(AppUser user)
    {
        if (!_byUsername.TryAdd(user.Username, user))
        {
            return false;
        }

        _byId[user.Id] = user;
        return true;
    }

    /// <summary>
    /// Returns all users currently in memory.
    /// </summary>
    public IReadOnlyCollection<AppUser> GetAll() => _byId.Values.ToArray();
}
