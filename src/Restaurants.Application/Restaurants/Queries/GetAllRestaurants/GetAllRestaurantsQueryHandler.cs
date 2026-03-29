using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Common;
using Restaurants.Application.Restaurants.DTOs;
using Restaurants.Domain.Repositories;
namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantsQueryHandler(ILogger<GetAllRestaurantsQueryHandler> logger,
        IMapper mapper,IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetAllRestaurantsQuery, PagedResult<RestaurantDto>>
    {
        public async Task<PagedResult<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting All Restaurants4");

            var (Restaurants,totalCount) = await restaurantsRepository.GetAllMatchingAsync(
                request.SearchPharse,request.PageSize,request.PageNumber,request.SortBy,request.SortDirection);

            var MappedRestaurants = mapper.Map<IEnumerable<RestaurantDto>>(Restaurants);

            var result = new PagedResult<RestaurantDto>(MappedRestaurants, totalCount, request.PageSize, request.PageNumber);

            return result;
        }
    }
}
