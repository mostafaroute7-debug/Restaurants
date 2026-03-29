using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System.Threading.Tasks;
using Xunit;

namespace Restaurants.Infrastructure.Authorization.Requirements.Tests
{
    public class CreateMultipleRestaurantsRequirementHandlerTests
    {
        [Fact()]
        public async Task HandleRequirementAsyncTest_UserHasCreatedMultipleRestaurants_ShouldSucceed()
        {
            // arrange

            var userContextMock = new Mock<IUserContext>();
            var currentUser = new CurrentUser("1", "test@test.com", [],null,null);
            userContextMock.Setup(m => m.GetCurrentUser()).Returns(currentUser);

            var restaurants = new List<Restaurant>()
            {
                new()
                {
                    OwnerId = currentUser.Id
                },
                new()
                {
                    OwnerId = currentUser.Id
                },
                new()
                {
                    OwnerId = "2"
                }
            };

            var restaurantRepositoryMock = new Mock<IRestaurantsRepository>();
            restaurantRepositoryMock.Setup(r=>r.GetAllAsync())
                .ReturnsAsync(restaurants);

            var requirement = new CreateMultipleRestaurantsRequirement(2);
            var handler = new CreateMultipleRestaurantsRequirementHandler(userContextMock.Object,
                restaurantRepositoryMock.Object);

            var context = new AuthorizationHandlerContext([requirement], null, null);

            await handler.HandleAsync(context);

            context.HasSucceeded.Should().BeTrue();
        }

        [Fact()]
        public async Task HandleRequirementAsyncTest_UserHasNotCreatedMultipleRestaurants_ShouldFail()
        {
            // arrange

            var userContextMock = new Mock<IUserContext>();
            var currentUser = new CurrentUser("1", "test@test.com", [], null, null);
            userContextMock.Setup(m => m.GetCurrentUser()).Returns(currentUser);

            var restaurants = new List<Restaurant>()
            {
                new()
                {
                    OwnerId = currentUser.Id
                },
                new()
                {
                    OwnerId = "2"
                }
            };

            var restaurantRepositoryMock = new Mock<IRestaurantsRepository>();
            restaurantRepositoryMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(restaurants);

            var requirement = new CreateMultipleRestaurantsRequirement(2);
            var handler = new CreateMultipleRestaurantsRequirementHandler(userContextMock.Object,
                restaurantRepositoryMock.Object);

            var context = new AuthorizationHandlerContext([requirement], null, null);

            await handler.HandleAsync(context);

            context.HasSucceeded.Should().BeFalse();
            context.HasFailed.Should().BeTrue();
        }
    }
}