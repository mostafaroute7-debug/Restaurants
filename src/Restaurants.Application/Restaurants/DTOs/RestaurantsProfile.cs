

using AutoMapper;
using Restaurants.Application.Dishes.DTOs;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.DTOs
{
    public class RestaurantsProfile :Profile
    {
        public RestaurantsProfile()
        {
            CreateMap<Restaurant, RestaurantDto>()
                .ForMember(Dest => Dest.City, Opt => Opt.MapFrom(Src => Src.Address == null ? null : Src.Address.City))
                .ForMember(Dest => Dest.Street, Opt => Opt.MapFrom(Src => Src.Address == null ? null : Src.Address.Street))
                .ForMember(Dest => Dest.PostalCode, Opt => Opt.MapFrom(Src => Src.Address == null ? null : Src.Address.PostalCode));

            CreateMap<CreateRestaurantCommand, Restaurant>()
                .ForMember(Dest => Dest.Address, Opt => Opt.MapFrom(Src => new Address()
                {
                    City = Src.City,
                    Street = Src.Street,
                    PostalCode = Src.PostalCode
                }));

            CreateMap<UpdateRestaurantCommand, Restaurant>();
        }
    }
}
