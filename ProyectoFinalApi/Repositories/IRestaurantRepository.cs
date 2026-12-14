using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public interface IRestaurantRepository
    {
        List<Restaurant> GetAll();
        Restaurant? GetById(int id);
        Restaurant? GetByEmail(string email);
        Restaurant Create(Restaurant restaurant);
        void Update(Restaurant restaurant);
        void Delete(Restaurant restaurant);
        bool EmailExists(string email, int? excludedId = null);
    }
}
