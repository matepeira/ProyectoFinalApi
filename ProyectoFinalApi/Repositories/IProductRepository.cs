using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetByRestaurantId(int restaurantId, int? categoryId = null);
        List<Product> GetByCategoryId(int categoryId);
        Product? GetById(int id);
        List<Product> GetFavorites(int? restaurantId = null);
        List<Product> GetPromotions(int? restaurantId = null);
        List<Product> GetTrackedByRestaurantId(int restaurantId);
        Product Create(Product product);
        void Update(Product product);
        void Delete(Product product);
        void SaveChanges();
    }
}
