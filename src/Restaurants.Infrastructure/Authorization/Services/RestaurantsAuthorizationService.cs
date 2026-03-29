using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Interfaces;

namespace Restaurants.Infrastructure.Authorization.Services
{
    public class RestaurantsAuthorizationService(ILogger<RestaurantsAuthorizationService> logger,
        IUserContext userContext) : IRestaurantsAuthorizationService
    {
        public bool Authorize(Restaurant restaurant, ResourceOperation resourceOperation)
        {
            var currentUser = userContext.GetCurrentUser();
            logger.LogInformation("Authorizing User {UserEmail}, to {Operation} for restaurant {RestaurantName}",
                currentUser.Email,
                resourceOperation,
                restaurant.Name);

            if (resourceOperation == ResourceOperation.Read || resourceOperation == ResourceOperation.Create)
            {
                logger.LogInformation("Create/Read Operation - Successful Authorization");
                return true;
            }

            if (resourceOperation == ResourceOperation.Delete && currentUser.IsInRole(UserRoles.Admin))
            {
                logger.LogInformation("Admin User, Delete operation- Successful Authorization");
                return true;
            }
            if ((resourceOperation == ResourceOperation.Delete || resourceOperation == ResourceOperation.Update)
                && currentUser.Id == restaurant.OwnerId)
            {

                logger.LogInformation("Restaurant owner - Successful Authorization");
                return true;
            }
            return false;
        }
    }
}
