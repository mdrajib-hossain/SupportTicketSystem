using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SupportTicketSystem.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.Parse(sub!);
        }
    }
}
