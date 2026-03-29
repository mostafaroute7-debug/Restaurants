using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant
{
    public class CreateRestaurantCommandHandler(ILogger<CreateRestaurantCommandHandler> logger,
        IMapper mapper,IRestaurantsRepository restaurantsRepository,
        IUserContext userContext) : IRequestHandler<CreateRestaurantCommand, int>
    {
        public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser();
            logger.LogInformation("{UserEmail} [{UserId}] is craeting New Restaurant {@Restaurant}",
                currentUser.Email,
                currentUser.Id,
                request);
            var MappedRestaurant = mapper.Map<Restaurant>(request);
            MappedRestaurant.OwnerId = currentUser.Id;
            int id = await restaurantsRepository.Create(MappedRestaurant);
            return id;
        }
    }
}
