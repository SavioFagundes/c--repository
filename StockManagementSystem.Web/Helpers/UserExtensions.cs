using System.Security.Claims;

namespace StockManagementSystem.Web.Helpers;

public static class UserExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }

    public static string GetDisplayName(this ClaimsPrincipal user)
    {
        return user.Identity?.Name ?? "Usuario";
    }
}
