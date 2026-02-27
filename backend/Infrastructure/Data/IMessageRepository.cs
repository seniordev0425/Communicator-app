using Backend.Core.Domain.Entities;

namespace Backend.Infrastructure.Data;

public interface IMessageRepository
{
    ChatMessage? GetByClientMessageId(Guid senderId, string clientMessageId);
    ChatMessage Save(ChatMessage message);
    long NextId();
    IReadOnlyCollection<ChatMessage> GetAll();
}
