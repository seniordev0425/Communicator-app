using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Common.Security;
using Backend.Common.Validation;
using Backend.Core.Services;
using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Api.Endpoints;

public static class MessageEndpoints
{
    /// <summary>
    /// Maps message inbox/thread/send endpoints for authenticated clients.
    /// </summary>
    public static IEndpointRouteBuilder MapMessageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/messages").RequireAuthorization().RequireRateLimiting("realtime");

        group.MapGet("/inbox", GetInbox);
        group.MapGet("/thread/{otherUserId:guid}", GetThread);
        group.MapPost("/send", SendAsync);

        return app;
    }

    /// <summary>
    /// Returns messages sent to the current user.
    /// </summary>
    private static IResult GetInbox(
        ClaimsPrincipal principal,
        long? sinceId,
        ICurrentUserAccessor accessor,
        IPresenceService presence,
        IMessageService messages)
    {
        var userId = accessor.GetUserId(principal);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        presence.Touch(userId.Value);
        return Results.Ok(messages.GetInbox(userId.Value, sinceId));
    }

    /// <summary>
    /// Returns conversation messages between current and selected user.
    /// </summary>
    private static IResult GetThread(
        ClaimsPrincipal principal,
        Guid otherUserId,
        long? sinceId,
        ICurrentUserAccessor accessor,
        IPresenceService presence,
        IMessageService messages)
    {
        var userId = accessor.GetUserId(principal);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        presence.Touch(userId.Value);
        return Results.Ok(messages.GetThread(userId.Value, otherUserId, sinceId));
    }

    /// <summary>
    /// Validates and persists an outgoing message.
    /// </summary>
    private static async Task<IResult> SendAsync(
        ClaimsPrincipal principal,
        SendMessageRequest request,
        ICurrentUserAccessor accessor,
        IPresenceService presence,
        IValidator<SendMessageRequest> validator,
        IMessageService messages,
        CancellationToken cancellationToken)
    {
        var userId = accessor.GetUserId(principal);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        presence.Touch(userId.Value);

        var validationError = await validator.ValidateAndGetErrorAsync(request, cancellationToken);
        if (validationError is not null)
        {
            return Results.BadRequest(validationError);
        }

        var result = messages.Send(userId.Value, request);
        if (!result.Success)
        {
            return Results.BadRequest(new ErrorResponse(result.Error ?? "Unable to send message."));
        }

        return Results.Ok(result.Message);
    }
}
