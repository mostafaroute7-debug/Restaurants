using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.DTOs;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;
using Restaurants.Domain.Constants;
using Restaurants.Infrastructure.Authorization;
using System.Threading.Tasks;

namespace Restaurants.API.Controllers
{
    [Route("api/restaurants")]
    [ApiController]
    [Authorize]
    public class RestaurantsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        //[Authorize(Policy =PolicyNames.CreatesAtLeast2Restaurants)]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAll([FromQuery]GetAllRestaurantsQuery query)
        {
            var Restuarants = await mediator.Send(query);
            return Ok(Restuarants);
        }
        [HttpGet("{Id}")]
        [Authorize(Policy = PolicyNames.HasNationality)]
        public async Task<ActionResult<RestaurantDto?>> GetById([FromRoute]int Id)
        {
            var Restaurant = await mediator.Send(new GetRestaurantByIdQuery(Id));
            return Ok(Restaurant);
        }
        [HttpDelete("{Id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRestaurant([FromRoute] int Id)
        {
            await mediator.Send(new DeleteRestaurantCommand(Id));

            return NoContent();
        }
        [HttpPatch("{Id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRestaurant([FromRoute] int Id,UpdateRestaurantCommand command)
        {
            command.Id = Id;
            await mediator.Send(command);
            return NoContent();
        } 
        [HttpPost]
        [Authorize(Roles =UserRoles.Owner)]
        public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantCommand command)
        {
            int Id = await mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { Id }, null);
        }
    }
}
