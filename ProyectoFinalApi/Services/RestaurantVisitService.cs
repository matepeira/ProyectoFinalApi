using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Models;
using ProyectoFinalApi.Repositories;

namespace ProyectoFinalApi.Services
{
    public class RestaurantVisitService : IRestaurantVisitService
    {
        private readonly IRestaurantVisitRepository restaurantVisitRepository;

        public RestaurantVisitService(IRestaurantVisitRepository restaurantVisitRepository)
        {
            this.restaurantVisitRepository = restaurantVisitRepository;
        }

        public void RegisterVisit(int restaurantId)
        {
            RestaurantVisit restaurantVisit = new RestaurantVisit
            {
                RestaurantId = restaurantId,
                VisitDate = DateTime.UtcNow
            };
            restaurantVisitRepository.Create(restaurantVisit);
        }

        public RestaurantVisitReportDto GetReport(int restaurantId)
        {
            return new RestaurantVisitReportDto
            {
                RestaurantId = restaurantId,
                TotalVisits = restaurantVisitRepository.GetTotalVisits(restaurantId)
            };
        }
    }
}
