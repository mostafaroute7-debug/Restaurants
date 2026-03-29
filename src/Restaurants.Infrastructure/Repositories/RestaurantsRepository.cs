using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Restaurants.Infrastructure.Repositories
{
    public class RestaurantsRepository(RestaurantsDbContext dbContext) : IRestaurantsRepository
    {
        public async Task<int> Create(Restaurant restaurant)
        {
            await dbContext.AddAsync(restaurant);
            await dbContext.SaveChangesAsync();
            return restaurant.Id;
        }

        public async Task Delete(Restaurant restaurant)
        {
            dbContext.Remove(restaurant);
            await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            return await dbContext.Restaurants.ToListAsync();
        }
        public async Task<(IEnumerable<Restaurant>,int)> GetAllMatchingAsync(string? searchPhrase,
            int pageSize, int pageNumber,
            string? sortBy, SortDirection sortDirection)
        {
            var searchPhraseLower = searchPhrase?.ToLower();

            var baseQuery =  dbContext
                .Restaurants
                .Where(r => searchPhraseLower == null || (r.Name.ToLower().Contains(searchPhraseLower) ||
                        r.Description.ToLower().Contains(searchPhraseLower)));

            var TotalCount = await baseQuery.CountAsync();

            if(sortBy != null)
            {
                var columnsSelector = new Dictionary<string, Expression<Func<Restaurant, object>>>
                {
                    {nameof(Restaurant.Name),r=>r.Name},
                    {nameof(Restaurant.Description),r=>r.Description},
                    {nameof(Restaurant.Category),r=>r.Category}
                };

                var selectedColumn = columnsSelector[sortBy];

                baseQuery = sortDirection == SortDirection.Ascending ?
                    baseQuery.OrderBy(selectedColumn) :
                    baseQuery.OrderByDescending(selectedColumn);
            }

            var restaurants = await baseQuery
                    .Skip((pageSize*pageNumber-1))
                    .Take(pageSize)
                    .ToListAsync();

            return (restaurants, TotalCount);
        }
        public async Task<Restaurant?> GetByIdAsync(int id)
        {
            return await dbContext.Restaurants
                .Include(X=>X.Dishes)
                .FirstOrDefaultAsync(X=>X.Id == id);
        }

        public async Task Update(Restaurant restaurant)
        {
            dbContext.Update(restaurant);
            await dbContext.SaveChangesAsync();
        }
    }
}
