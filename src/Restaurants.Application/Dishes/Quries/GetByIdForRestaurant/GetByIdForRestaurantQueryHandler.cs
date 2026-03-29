using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.DTOs;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Quries.GetByIdForRestaurant
{
    public class GetByIdForRestaurantQueryHandler(ILogger<GetByIdForRestaurantQueryHandler> logger,
        IMapper mapper,IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetByIdForRestaurantQuery, DishDto>
    {
        public async Task<DishDto> Handle(GetByIdForRestaurantQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Retrieving dishe : {disheId} for restaurant with id {@RestaurantId}", request.DishId,request.RestaurantId);
            var restaurant = await restaurantsRepository.GetByIdAsync(request.RestaurantId)
              ?? throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());

            var dish = restaurant.Dishes.FirstOrDefault(X=>X.Id == request.DishId)
                 ?? throw new NotFoundException(nameof(Dish), request.DishId.ToString());

            var MappedDishe = mapper.Map<DishDto>(dish);
            return MappedDishe;

        }
    }
}
