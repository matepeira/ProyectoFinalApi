using Microsoft.AspNetCore.Identity;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Models;
using ProyectoFinalApi.Repositories;

namespace ProyectoFinalApi.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository restaurantRepository;
        private readonly IPasswordHasher<Restaurant> passwordHasher;

        public RestaurantService(
            IRestaurantRepository restaurantRepository,
            IPasswordHasher<Restaurant> passwordHasher)
        {
            this.restaurantRepository = restaurantRepository;
            this.passwordHasher = passwordHasher;
        }

        public List<RestaurantDto> GetAll()
        {
            return restaurantRepository.GetAll()
                .Select(restaurant => MapToDto(restaurant))
                .ToList();
        }

        public RestaurantDto? GetById(int id)
        {
            Restaurant? restaurant = restaurantRepository.GetById(id);
            if (restaurant == null)
            {
                return null;
            }

            return MapToDto(restaurant);
        }

        public RestaurantDto? Create(CreateRestaurantDto restaurantDto)
        {
            string email = restaurantDto.Email.Trim().ToLower();
            if (restaurantRepository.EmailExists(email))
            {
                return null;
            }

            Restaurant restaurant = new Restaurant
            {
                Name = restaurantDto.Name.Trim(),
                Email = email,
                Address = restaurantDto.Address?.Trim(),
                Phone = restaurantDto.Phone?.Trim()
            };
            restaurant.Password = passwordHasher.HashPassword(restaurant, restaurantDto.Password);

            return MapToDto(restaurantRepository.Create(restaurant));
        }

        public bool Update(int id, UpdateRestaurantDto restaurantDto)
        {
            Restaurant? restaurant = restaurantRepository.GetById(id);
            if (restaurant == null)
            {
                return false;
            }

            string email = restaurantDto.Email.Trim().ToLower();
            if (restaurantRepository.EmailExists(email, id))
            {
                return false;
            }

            restaurant.Name = restaurantDto.Name.Trim();
            restaurant.Email = email;
            restaurant.Address = restaurantDto.Address?.Trim();
            restaurant.Phone = restaurantDto.Phone?.Trim();
            if (!string.IsNullOrWhiteSpace(restaurantDto.Password))
            {
                restaurant.Password = passwordHasher.HashPassword(restaurant, restaurantDto.Password);
            }

            restaurantRepository.Update(restaurant);
            return true;
        }

        public bool Delete(int id)
        {
            Restaurant? restaurant = restaurantRepository.GetById(id);
            if (restaurant == null)
            {
                return false;
            }

            restaurantRepository.Delete(restaurant);
            return true;
        }

        public bool EmailExists(string email, int? excludedId = null)
        {
            return restaurantRepository.EmailExists(email.Trim().ToLower(), excludedId);
        }

        private RestaurantDto MapToDto(Restaurant restaurant)
        {
            return new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Email = restaurant.Email,
                Address = restaurant.Address,
                Phone = restaurant.Phone
            };
        }
    }
}