using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Models;
using ProyectoFinalApi.Repositories;

namespace ProyectoFinalApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository productRepository;
        private readonly IRestaurantService restaurantService;
        private readonly ICategoryService categoryService;

        public ProductService(
            IProductRepository productRepository,
            IRestaurantService restaurantService,
            ICategoryService categoryService)
        {
            this.productRepository = productRepository;
            this.restaurantService = restaurantService;
            this.categoryService = categoryService;
        }

        public List<ProductDto> GetByRestaurantId(int restaurantId, int? categoryId = null)
        {
            return productRepository.GetByRestaurantId(restaurantId, categoryId)
                .Select(product => MapToDto(product))
                .ToList();
        }

        public List<ProductDto> GetByCategoryId(int categoryId)
        {
            return productRepository.GetByCategoryId(categoryId)
                .Select(product => MapToDto(product))
                .ToList();
        }

        public ProductDto? GetById(int id)
        {
            Product? product = productRepository.GetById(id);
            if (product == null)
            {
                return null;
            }
            return MapToDto(product);
        }

        public List<ProductDto> GetFavorites(int? restaurantId = null)
        {
            return productRepository.GetFavorites(restaurantId)
                .Select(product => MapToDto(product))
                .ToList();
        }

        public List<ProductDto> GetPromotions(int? restaurantId = null)
        {
            return productRepository.GetPromotions(restaurantId)
                .Select(product => MapToDto(product))
                .ToList();
        }

        public ProductDto? Create(int restaurantId, CreateProductDto productDto)
        {
            if (!RestaurantExists(restaurantId) || !CategoryBelongsToRestaurant(productDto.CategoryId, restaurantId))
            {
                return null;
            }

            Product product = new Product
            {
                Name = productDto.Name.Trim(),
                Description = productDto.Description?.Trim(),
                Price = productDto.Price,
                IsFavorite = productDto.IsFavorite,
                DiscountPercentage = productDto.DiscountPercentage,
                HasHappyHour = productDto.HasHappyHour,
                CategoryId = productDto.CategoryId,
                RestaurantId = restaurantId
            };

            Product createdProduct = productRepository.Create(product);
            return GetById(createdProduct.Id);
        }

        public bool Update(int id, int restaurantId, UpdateProductDto productDto)
        {
            Product? product = productRepository.GetById(id);
            if (product == null || product.RestaurantId != restaurantId ||
                !CategoryBelongsToRestaurant(productDto.CategoryId, restaurantId))
            {
                return false;
            }

            product.Name = productDto.Name.Trim();
            product.Description = productDto.Description?.Trim();
            product.Price = productDto.Price;
            product.IsFavorite = productDto.IsFavorite;
            product.DiscountPercentage = productDto.DiscountPercentage;
            product.HasHappyHour = productDto.HasHappyHour;
            product.CategoryId = productDto.CategoryId;
            productRepository.Update(product);
            return true;
        }

        public bool Delete(int id, int restaurantId)
        {
            Product? product = productRepository.GetById(id);
            if (product == null || product.RestaurantId != restaurantId)
            {
                return false;
            }

            productRepository.Delete(product);
            return true;
        }

        public bool UpdateDiscount(int id, int restaurantId, UpdateProductDiscountDto productDto)
        {
            if (!productDto.DiscountPercentage.HasValue)
            {
                return false;
            }

            Product? product = productRepository.GetById(id);
            if (product == null || product.RestaurantId != restaurantId)
            {
                return false;
            }

            product.DiscountPercentage = productDto.DiscountPercentage.Value;
            productRepository.Update(product);
            return true;
        }

        public bool UpdateHappyHour(int id, int restaurantId, UpdateProductHappyHourDto productDto)
        {
            if (!productDto.HasHappyHour.HasValue)
            {
                return false;
            }

            Product? product = productRepository.GetById(id);
            if (product == null || product.RestaurantId != restaurantId)
            {
                return false;
            }

            product.HasHappyHour = productDto.HasHappyHour.Value;
            productRepository.Update(product);
            return true;
        }

        public bool IncreasePrices(int restaurantId, decimal percentage)
        {
            if (percentage <= 0 || percentage > 100 || !RestaurantExists(restaurantId))
            {
                return false;
            }

            List<Product> products = productRepository.GetByRestaurantId(restaurantId);
            decimal multiplier = 1m + percentage / 100m;
            const decimal maximumPrice = 100000000m;

            foreach (Product product in products)
            {
                if (product.Price <= 0 || product.Price > maximumPrice / multiplier)
                {
                    return false;
                }

                decimal updatedPrice = Math.Round(product.Price * multiplier, 2);
                if (updatedPrice < 0.01m || updatedPrice > maximumPrice)
                {
                    return false;
                }
            }

            foreach (Product product in products)
            {
                product.Price = Math.Round(product.Price * multiplier, 2);
            }

            productRepository.SaveChanges();
            return true;
        }

        private bool RestaurantExists(int restaurantId)
        {
            return restaurantService.GetById(restaurantId) != null;
        }

        private bool CategoryBelongsToRestaurant(int categoryId, int restaurantId)
        {
            CategoryDto? category = categoryService.GetById(categoryId);
            return category != null && category.RestaurantId == restaurantId;
        }

        private ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                IsFavorite = product.IsFavorite,
                DiscountPercentage = product.DiscountPercentage,
                HasHappyHour = product.HasHappyHour,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                RestaurantId = product.RestaurantId
            };
        }
    }
}
