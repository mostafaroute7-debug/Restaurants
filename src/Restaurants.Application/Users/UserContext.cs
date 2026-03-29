using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Restaurants.Application.Users
{
    public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        public CurrentUser? GetCurrentUser()
        {
            var user = httpContextAccessor?.HttpContext?.User;
            if (user == null)
            {
                throw new InvalidOperationException("User Context is not present");
            }
            if (user.Identity == null || !user.Identity.IsAuthenticated)
            {
                return null;
            }
            var userId = user.FindFirst(C => C.Type == ClaimTypes.NameIdentifier)!.Value;
            var email = user.FindFirst(C => C.Type == ClaimTypes.Email)!.Value;
            var roles = user.Claims.Where(C => C.Type == ClaimTypes.Role)!.Select(C => C.Value);
            var nationality = user.FindFirst(C => C.Type == "Nationality")?.Value;
            var dateOfBirthString = user.FindFirst(C => C.Type == "DateOfBirth")?.Value;
            var dateOfBirth = dateOfBirthString == null ? (DateOnly?)null
                : DateOnly.ParseExact(dateOfBirthString, "yyyy-MM-dd");
            return new CurrentUser(userId, email, roles,nationality,dateOfBirth);
        }
    }
}
