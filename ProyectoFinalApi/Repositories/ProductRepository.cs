using Microsoft.EntityFrameworkCore;
using ProyectoFinalApi.Data;
using ProyectoFinalApi.Models;

namespace ProyectoFinalApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext context;

        public ProductRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public List<Product> GetByRestaurantId(int restaurantId, int? categoryId = null)
        {
            if (categoryId == null)
            {
                return context.Products
                    .Include(product => product.Category)
                    .Where(product => product.RestaurantId == restaurantId)
                    .ToList();
            }

            return context.Products
                .Include(product => product.Category)
                .Where(product => product.RestaurantId == restaurantId && product.CategoryId == categoryId)
                .ToList();
        }

        public List<Product> GetByCategoryId(int categoryId)
        {
            return context.Products
                .Include(product => product.Category)
                .Where(product => product.CategoryId == categoryId)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return context.Products
                .Include(product => product.Category)
                .FirstOrDefault(product => product.Id == id);
        }

        public List<Product> GetFavorites(int? restaurantId = null)
        {
            if (restaurantId == null)
            {
                return context.Products
                    .Include(product => product.Category)
                    .Where(product => product.IsFavorite)
                    .ToList();
            }

            return context.Products
                .Include(product => product.Category)
                .Where(product => product.IsFavorite && product.RestaurantId == restaurantId)
                .ToList();
        }

        public List<Product> GetPromotions(int? restaurantId = null)
        {
            if (restaurantId == null)
            {
                return context.Products
                    .Include(product => product.Category)
                    .Where(product => product.DiscountPercentage > 0 || product.HasHappyHour)
                    .ToList();
            }

            return context.Products
                .Include(product => product.Category)
                .Where(product => product.RestaurantId == restaurantId && (product.DiscountPercentage > 0 || product.HasHappyHour))
                .ToList();
        }

        public Product Create(Product product)
        {
            context.Products.Add(product);
            context.SaveChanges();
            return product;
        }

        public void Update(Product product)
        {
            context.Products.Update(product);
            context.SaveChanges();
        }

        public void Delete(Product product)
        {
            context.Products.Remove(product);
            context.SaveChanges();
        }

        public void SaveChanges()
        {
            context.SaveChanges();
        }
    }
}
