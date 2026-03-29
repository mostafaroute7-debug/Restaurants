using FluentAssertions;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Restaurants.API.Controllers;
using Restaurants.API.Tests;
using Restaurants.Application.Restaurants.DTOs;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Restaurants.API.Controllers.Tests
{
    public class RestaurantsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly Mock<IRestaurantsRepository> _restaurantsRepositoryMock = new();

        public RestaurantsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddSingleton<IPolicyEvaluator, FakePolicyEvaluator>();
                    services.Replace(ServiceDescriptor.Scoped(typeof(IRestaurantsRepository), _ => _restaurantsRepositoryMock.Object));
                });
            });
        }
        [Fact()]
        public async Task GetAllForValidRequest_Returns200OK()
        {
            // arrange 
            var client = _factory.CreateClient();

            // act
            var result = await client.GetAsync("api/restaurants?PageNumber=1&PageSize=10");

            // assert

            result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        }

        [Fact()]
        public async Task GetAllForInValidRequest_Returns400OK()
        {
            // arrange 
            var client = _factory.CreateClient();

            // act
            var result = await client.GetAsync("api/restaurants");

            // assert

            result.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }

        [Fact()]
        public async Task GetById_ForNonExistingId_ShouldReturn404NotFound()
        {
            var id = 1123;

            _restaurantsRepositoryMock.Setup(m => m.GetByIdAsync(id))
                .ReturnsAsync((Restaurant?)null);

            var client = _factory.CreateClient();



            // act
            var result = await client.GetAsync($"api/restaurants/{id}");

            result.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
        [Fact()]
        public async Task GetById_ForExistingId_ShouldReturn200OK()
        {
            var id = 99;

            var restaurant = new Restaurant()
            {
                Id = id,
                Name = "Test Name",
                Description = "Test"
            };

            _restaurantsRepositoryMock.Setup(m => m.GetByIdAsync(id))
                .ReturnsAsync(restaurant);

            var client = _factory.CreateClient();



            // act
            var result = await client.GetAsync($"api/restaurants/{id}");
            var restaurantDto = await result.Content.ReadFromJsonAsync<RestaurantDto>();


            result.StatusCode.Should().Be(HttpStatusCode.OK);
            restaurantDto.Should().NotBeNull();
            restaurantDto.Name.Should().Be("Test Name");
            restaurantDto.Description.Should().Be("Test");
        }
    }
}