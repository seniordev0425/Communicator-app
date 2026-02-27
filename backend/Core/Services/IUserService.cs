using Backend.Application.DTOs.Responses;

namespace Backend.Core.Services;

public interface IUserService
{
    IReadOnlyCollection<UserResponse> GetOtherUsers(Guid currentUserId);
}
