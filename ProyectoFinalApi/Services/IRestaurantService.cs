using ProyectoFinalApi.DTOs;

namespace ProyectoFinalApi.Services
{
    public interface IRestaurantService
    {
        List<RestaurantDto> GetAll();
        RestaurantDto? GetById(int id);
        RestaurantDto? Create(CreateRestaurantDto restaurantDto);
        bool Update(int id, UpdateRestaurantDto restaurantDto);
        bool Delete(int id);
        bool EmailExists(string email, int? excludedId = null);
    }
}
