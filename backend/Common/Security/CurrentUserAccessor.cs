using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Backend.Common.Security;

public interface ICurrentUserAccessor
{
    Guid? GetUserId(ClaimsPrincipal principal);
}

public sealed class CurrentUserAccessor : ICurrentUserAccessor
{
    /// <summary>
    /// Resolves the current user id from supported JWT claim variants.
    /// </summary>
    public Guid? GetUserId(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                  ?? principal.FindFirstValue("sub")
                  ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(sub, out var userId) ? userId : null;
    }
}
