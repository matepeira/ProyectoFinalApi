using ProyectoFinalApi.Data;
using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext context;

        public CategoryRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public List<Category> GetByRestaurantId(int restaurantId)
        {
            return context.Categories
                .Where(category => category.RestaurantId == restaurantId)
                .ToList();
        }

        public Category? GetById(int id)
        {
            return context.Categories.Find(id);
        }

        public Category Create(Category category)
        {
            context.Categories.Add(category);
            context.SaveChanges();
            return category;
        }

        public void Update(Category category)
        {
            context.Categories.Update(category);
            context.SaveChanges();
        }

        public void Delete(Category category)
        {
            context.Categories.Remove(category);
            context.SaveChanges();
        }

        public bool NameExists(string name, int restaurantId, int? excludedId = null)
        {
            string normalizedName = name.ToLower();

            if (excludedId == null)
            {
                return context.Categories.Any(category =>
                    category.RestaurantId == restaurantId &&
                    category.Name.ToLower() == normalizedName);
            }

            return context.Categories.Any(category =>
                category.RestaurantId == restaurantId &&
                category.Name.ToLower() == normalizedName &&
                category.Id != excludedId);
        }

        public bool HasProducts(int categoryId)
        {
            return context.Products.Any(product => product.CategoryId == categoryId);
        }
    }
}
