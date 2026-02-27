using Backend.Application.DTOs.Responses;
using Backend.Infrastructure.Data;

namespace Backend.Core.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IPresenceService _presence;

    public UserService(IUserRepository users, IPresenceService presence)
    {
        _users = users;
        _presence = presence;
    }

    /// <summary>
    /// Returns all users except the current one with computed presence status.
    /// </summary>
    public IReadOnlyCollection<UserResponse> GetOtherUsers(Guid currentUserId)
    {
        return _users.GetAll()
            .Where(u => u.Id != currentUserId)
            .Select(u => new UserResponse(u.Id, u.Username, _presence.IsOnline(u.Id)))
            .OrderBy(u => u.Username)
            .ToArray();
    }
}
