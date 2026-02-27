using System.Collections.Concurrent;

namespace Backend.Core.Services;

public sealed class PresenceService : IPresenceService
{
    private static readonly TimeSpan OnlineWindow = TimeSpan.FromSeconds(10);
    private readonly ConcurrentDictionary<Guid, DateTime> _lastSeenUtc = new();

    /// <summary>
    /// Updates the user's last-seen timestamp.
    /// </summary>
    public void Touch(Guid userId)
    {
        _lastSeenUtc[userId] = DateTime.UtcNow;
    }

    /// <summary>
    /// Returns whether the user has been active within the online window.
    /// </summary>
    public bool IsOnline(Guid userId)
    {
        if (!_lastSeenUtc.TryGetValue(userId, out var lastSeen))
        {
            return false;
        }

        return DateTime.UtcNow - lastSeen <= OnlineWindow;
    }
}
