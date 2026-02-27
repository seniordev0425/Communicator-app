using Backend.Application.DTOs.Requests;
using Backend.Application.Validators;
using Backend.Core.Services;
using Backend.Infrastructure.Data;

namespace Backend.UnitTests;

public class MessagingAndValidationTests
{
    /// <summary>
    /// Ensures weak registration passwords are rejected.
    /// </summary>
    [Fact]
    public async Task RegisterValidator_RejectsWeakPassword()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest("user_test", "weak");
        var result = await validator.ValidateAsync(request);

        Assert.False(result.IsValid);
    }

    /// <summary>
    /// Ensures retries with same clientMessageId do not create duplicates.
    /// </summary>
    [Fact]
    public void MessageService_DeduplicatesByClientMessageId()
    {
        var users = new InMemoryUserRepository();
        var messages = new InMemoryMessageRepository();
        var service = new MessageService(users, messages);

        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        users.Add(new(senderId, "sender", "hash", "salt"));
        users.Add(new(receiverId, "receiver", "hash", "salt"));

        var request = new SendMessageRequest(receiverId, "hello", "same-id");

        var first = service.Send(senderId, request);
        var second = service.Send(senderId, request);

        Assert.True(first.Success);
        Assert.True(second.Success);
        Assert.NotNull(first.Message);
        Assert.NotNull(second.Message);
        Assert.Equal(first.Message!.Id, second.Message!.Id);
    }
}