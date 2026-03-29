using MediatR;
using Restaurants.Application.Dishes.DTOs;

namespace Restaurants.Application.Dishes.Quries.GetByIdForRestaurant
{
    public class GetByIdForRestaurantQuery(int restaurantId,int dishId):IRequest<DishDto>
    {
        public int RestaurantId { get; } = restaurantId;
        public int DishId { get; } = dishId;
    }
}
