using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;

namespace Backend.Core.Services;

public interface IMessageService
{
    (bool Success, string? Error, MessageResponse? Message) Send(Guid senderId, SendMessageRequest request);
    IReadOnlyCollection<MessageResponse> GetInbox(Guid currentUserId, long? sinceId);
    IReadOnlyCollection<MessageResponse> GetThread(Guid currentUserId, Guid otherUserId, long? sinceId);
}
