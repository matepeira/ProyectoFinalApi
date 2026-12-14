using ProyectoFinalApi.DTOs;

namespace ProyectoFinalApi.Services
{
    public interface IProductService
    {
        List<ProductDto> GetByRestaurantId(int restaurantId, int? categoryId = null);
        List<ProductDto> GetByCategoryId(int categoryId);
        ProductDto? GetById(int id);
        List<ProductDto> GetFavorites(int? restaurantId = null);
        List<ProductDto> GetPromotions(int? restaurantId = null);
        ProductDto? Create(int restaurantId, CreateProductDto productDto);
        bool Update(int id, int restaurantId, UpdateProductDto productDto);
        bool Delete(int id, int restaurantId);
        bool UpdateDiscount(int id, int restaurantId, UpdateProductDiscountDto productDto);
        bool UpdateHappyHour(int id, int restaurantId, UpdateProductHappyHourDto productDto);
        bool IncreasePrices(int restaurantId, decimal percentage);
    }
}
