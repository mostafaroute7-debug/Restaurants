using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.DTOs;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Quries.GetAllDishes
{
    public class GetDishesForRestaurantQueryHandler(IDishesRepository dishesRepository,
        IRestaurantsRepository restaurantsRepository,
        IMapper mapper ,ILogger<GetDishesForRestaurantQueryHandler> logger) : IRequestHandler<GetDishesForRestaurantsQuery, IEnumerable<DishDto>>
    {
        public async Task<IEnumerable<DishDto>> Handle(GetDishesForRestaurantsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Retrieving dishes for restaurant with id {@RestaurantId}",request.RestaurantId);
            var restaurant = await restaurantsRepository.GetByIdAsync(request.RestaurantId)
              ?? throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());
            var MappedDishes = mapper.Map<IEnumerable<DishDto>>(restaurant.Dishes);
            return MappedDishes;

        }
    }
}
