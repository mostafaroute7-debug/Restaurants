using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using Restaurants.Domain.Constants;
using System.Security.Claims;
using Xunit;
namespace Restaurants.Application.Users.Tests
{
    public class UserContextTests
    {
        [Fact()]
        public void GetCurrentUser_WithAuthenticatedUser_ShouldReturnCurrentUser()
        {

            // arrange
            var dateOfBirth = new DateOnly(1990, 1, 1);
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,"1"),
                new Claim(ClaimTypes.Email,"test@test.com"),
                new Claim(ClaimTypes.Role,UserRoles.Admin),
                new Claim(ClaimTypes.Role,UserRoles.User),
                new Claim("Nationality","German"),
                new Claim("DateOfBirth",dateOfBirth.ToString("yyyy-MM-dd"))
            };

            var user = new ClaimsPrincipal(new ClaimsIdentity(claims,"Test"));

            httpContextAccessorMock.Setup(X=>X.HttpContext).Returns(new DefaultHttpContext()
            {
                User = user,
            });

            var userContext = new UserContext(httpContextAccessorMock.Object);


            // Act

            var currentUser = userContext.GetCurrentUser();

            // asset

            currentUser.Should().NotBeNull();
            currentUser.Id.Should().Be("1");
            currentUser.Email.Should().Be("test@test.com");
            currentUser.Roles.Should().ContainInOrder(UserRoles.Admin, UserRoles.User);
            currentUser.Nationality.Should().Be("German");
            currentUser.DateOfBirth.Should().Be(dateOfBirth);

        }

        [Fact]
        public void GetCurrentUser_WithUserNotPresent_ThrowsInvalidOperationException()
        {
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            httpContextAccessorMock.Setup(X => X.HttpContext).Returns((HttpContext)null);
            var userContext = new UserContext(httpContextAccessorMock.Object);


            Action action = () => userContext.GetCurrentUser();

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("User Context is not present");
        }
    }
}