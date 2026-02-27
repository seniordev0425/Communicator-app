namespace Backend.Core.Services;

public interface IPresenceService
{
    void Touch(Guid userId);
    bool IsOnline(Guid userId);
}
