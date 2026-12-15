using ProyectoFinalApi.Data;
using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly ApplicationDbContext context;

        public RestaurantRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public List<Restaurant> GetAll()
        {
            return context.Restaurants.ToList();
        }

        public Restaurant? GetById(int id)
        {
            return context.Restaurants.Find(id);
        }

        public Restaurant? GetByEmail(string email)
        {
            return context.Restaurants.FirstOrDefault(restaurant => restaurant.Email == email);
        }

        public Restaurant Create(Restaurant restaurant)
        {
            context.Restaurants.Add(restaurant);
            context.SaveChanges();
            return restaurant;
        }

        public void Update(Restaurant restaurant)
        {
            context.Restaurants.Update(restaurant);
            context.SaveChanges();
        }

        public void Delete(Restaurant restaurant)
        {
            context.Restaurants.Remove(restaurant);
            context.SaveChanges();
        }

        public bool EmailExists(string email, int? excludedId = null)
        {
            if (excludedId == null)
            {
                return context.Restaurants.Any(restaurant => restaurant.Email == email);
            }

            return context.Restaurants.Any(restaurant => restaurant.Email == email && restaurant.Id != excludedId.Value);
        }
    }
}