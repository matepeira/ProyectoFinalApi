using ProyectoFinalApi.Data;
using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public class RestaurantVisitRepository : IRestaurantVisitRepository
    {
        private readonly ApplicationDbContext context;

        public RestaurantVisitRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public void Create(RestaurantVisit restaurantVisit)
        {
            context.RestaurantVisits.Add(restaurantVisit);
            context.SaveChanges();
        }

        public int GetTotalVisits(int restaurantId)
        {
            return context.RestaurantVisits.Count(visit => visit.RestaurantId == restaurantId);
        }
    }
}
