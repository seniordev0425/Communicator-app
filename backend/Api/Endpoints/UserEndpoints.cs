using Backend.Common.Security;
using Backend.Core.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Api.Endpoints;

public static class UserEndpoints
{
    /// <summary>
    /// Maps user listing endpoint for authenticated clients.
    /// </summary>
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/users", [Authorize] (ClaimsPrincipal principal, ICurrentUserAccessor accessor, IUserService users, IPresenceService presence) =>
        {
            var userId = accessor.GetUserId(principal);
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            // Any authenticated activity refreshes the user's presence timestamp.
            presence.Touch(userId.Value);

            return Results.Ok(users.GetOtherUsers(userId.Value));
        }).RequireRateLimiting("realtime");

        return app;
    }
}
