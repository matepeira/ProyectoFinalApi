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
            IQueryable<Product> query = context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.RestaurantId == restaurantId);

            if (categoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == categoryId.Value);
            }

            return query.ToList();
        }

        public List<Product> GetByCategoryId(int categoryId)
        {
            return context.Products
                .AsNoTracking()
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
            IQueryable<Product> query = context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.IsFavorite);

            if (restaurantId.HasValue)
            {
                query = query.Where(product => product.RestaurantId == restaurantId.Value);
            }

            return query.ToList();
        }

        public List<Product> GetPromotions(int? restaurantId = null)
        {
            IQueryable<Product> query = context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.DiscountPercentage > 0 || product.HasHappyHour);

            if (restaurantId.HasValue)
            {
                query = query.Where(product => product.RestaurantId == restaurantId.Value);
            }

            return query.ToList();
        }

        public List<Product> GetTrackedByRestaurantId(int restaurantId)
        {
            return context.Products
                .Where(product => product.RestaurantId == restaurantId)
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
