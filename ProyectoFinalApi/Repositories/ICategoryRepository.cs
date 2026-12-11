using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public interface ICategoryRepository
    {
        List<Category> GetByRestaurantId(int restaurantId);
        Category? GetById(int id);
        Category Create(Category category);
        void Update(Category category);
        void Delete(Category category);
        bool NameExists(string name, int restaurantId, int? excludedId = null);
        bool HasProducts(int categoryId);
    }
}
