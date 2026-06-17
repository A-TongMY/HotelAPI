using System;
using System.Security.Claims;

namespace HotelBooking.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Returns the Supabase user UUID from the 'sub' JWT claim.</summary>
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? user.FindFirstValue("sub")
                  ?? throw new InvalidOperationException("User ID claim not found.");
        return Guid.Parse(sub);
    }

    public static bool IsStaff(this ClaimsPrincipal user) =>
        user.IsInRole("staff");
}
