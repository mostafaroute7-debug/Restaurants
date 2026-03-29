using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repositories;
using System.Threading.Tasks;
using Xunit;
namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant.Tests
{
    public class UpdateRestaurantCommandHandlerTests
    {
        private readonly Mock<ILogger<UpdateRestaurantCommandHandler>> _loggerMock;
        private readonly Mock<IRestaurantsRepository> _restaurantsRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IRestaurantsAuthorizationService> _authorizationServiceMock;
        private readonly UpdateRestaurantCommandHandler _handler;

        public UpdateRestaurantCommandHandlerTests()
        {
            _loggerMock = new Mock<ILogger<UpdateRestaurantCommandHandler>>();
            _restaurantsRepositoryMock = new Mock<IRestaurantsRepository>();
            _mapperMock = new Mock<IMapper>();
            _authorizationServiceMock = new Mock<IRestaurantsAuthorizationService>();

            _handler = new UpdateRestaurantCommandHandler(_loggerMock.Object,
                _restaurantsRepositoryMock.Object,
                _mapperMock.Object, _authorizationServiceMock.Object);
        }

        [Fact()]
        public async Task Handle_WithValidRequest_ShouldUdpateRestaurant()
        {
            // arrange
            var restaurantId = 1;
            var command = new UpdateRestaurantCommand()
            {
                Id = restaurantId,
                Name = "New test",
                Description = "New Description",
                HasDelivery = true
            };

            var restaurant = new Restaurant()
            {
                Id = restaurantId,
                Name = "Test",
                Description = "Test"
            };


            _restaurantsRepositoryMock.Setup(r => r.GetByIdAsync(restaurantId))
                .ReturnsAsync(restaurant);

            _authorizationServiceMock.Setup(m => m.Authorize(restaurant, ResourceOperation.Update))
                .Returns(true);

            // act 

            await _handler.Handle(command,CancellationToken.None);

            // assert

            _restaurantsRepositoryMock.Verify(r=>r.Update(restaurant), Times.Once);
            _mapperMock.Verify(m => m.Map(command, restaurant), Times.Once);
        }
        [Fact]
        public async Task Handle_WithNotExistingRestaurant_ShouldThrowNotFoundException()
        {
            var restaurantId = 2;
            var request = new UpdateRestaurantCommand
            {
                Id = restaurantId
            };

            _restaurantsRepositoryMock.Setup(r => r.GetByIdAsync(restaurantId))
                .ReturnsAsync((Restaurant?)null);

            Func<Task> act = async () => await _handler.Handle(request,CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"Restaurant with Id {restaurantId} Not Exist");


        }
        [Fact]
        public async Task Handle_WithUnauthrizedUser_ShouldThrowForbidException()
        {
            // arrange

            var restaurantId = 3;
            var request = new UpdateRestaurantCommand
            {
                Id = restaurantId
            };

            var existingRestaurant = new Restaurant()
            {
                Id = restaurantId,
            };

            _restaurantsRepositoryMock.Setup(r=>r.GetByIdAsync(restaurantId))
                .ReturnsAsync(existingRestaurant);

            _authorizationServiceMock.Setup(m => m.Authorize(existingRestaurant,
                ResourceOperation.Update))
             .Returns(false);

            Func<Task> act = async () => await _handler.Handle(request, CancellationToken.None);

            await act.Should().ThrowAsync<ForbidException>();

        }
    }
}