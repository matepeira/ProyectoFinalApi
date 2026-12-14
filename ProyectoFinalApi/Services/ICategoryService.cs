using ProyectoFinalApi.DTOs;

namespace ProyectoFinalApi.Services
{
    public interface ICategoryService
    {
        List<CategoryDto> GetByRestaurantId(int restaurantId);
        CategoryDto? GetById(int id);
        CategoryDto? Create(int restaurantId, CreateCategoryDto categoryDto);
        bool Update(int id, int restaurantId, UpdateCategoryDto categoryDto);
        bool Delete(int id, int restaurantId);
        bool RestaurantExists(int restaurantId);
        bool NameExists(string name, int restaurantId, int? excludedId = null);
        bool HasProducts(int categoryId);
    }
}
