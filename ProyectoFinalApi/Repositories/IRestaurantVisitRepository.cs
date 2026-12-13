using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public interface IRestaurantVisitRepository
    {
        void Create(RestaurantVisit restaurantVisit);
        int GetTotalVisits(int restaurantId);
    }
}
