using ProyectoFinalApi.DTOs;

namespace ProyectoFinalApi.Services
{
    public interface IRestaurantVisitService
    {
        void RegisterVisit(int restaurantId);
        RestaurantVisitReportDto GetReport(int restaurantId);
    }
}
