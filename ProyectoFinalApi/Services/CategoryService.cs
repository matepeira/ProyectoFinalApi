using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Models;
using ProyectoFinalApi.Repositories;

namespace ProyectoFinalApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IRestaurantService restaurantService;

        public CategoryService(ICategoryRepository categoryRepository, IRestaurantService restaurantService)
        {
            this.categoryRepository = categoryRepository;
            this.restaurantService = restaurantService;
        }

        public List<CategoryDto> GetByRestaurantId(int restaurantId)
        {
            return categoryRepository.GetByRestaurantId(restaurantId).Select(MapToDto).ToList();
        }

        public CategoryDto? GetById(int id)
        {
            Category? category = categoryRepository.GetById(id);
            return category == null ? null : MapToDto(category);
        }

        public CategoryDto? Create(int restaurantId, CreateCategoryDto categoryDto)
        {
            string name = NormalizeName(categoryDto.Name);
            if (!RestaurantExists(restaurantId) || string.IsNullOrWhiteSpace(name) || NameExists(name, restaurantId))
            {
                return null;
            }

            Category category = new Category
            {
                Name = name,
                RestaurantId = restaurantId
            };

            return MapToDto(categoryRepository.Create(category));
        }

        public bool Update(int id, int restaurantId, UpdateCategoryDto categoryDto)
        {
            Category? category = categoryRepository.GetById(id);
            if (category == null || category.RestaurantId != restaurantId)
            {
                return false;
            }

            string name = NormalizeName(categoryDto.Name);
            if (string.IsNullOrWhiteSpace(name) || NameExists(name, restaurantId, id))
            {
                return false;
            }

            category.Name = name;
            categoryRepository.Update(category);
            return true;
        }

        public bool Delete(int id, int restaurantId)
        {
            Category? category = categoryRepository.GetById(id);
            if (category == null || category.RestaurantId != restaurantId || HasProducts(id))
            {
                return false;
            }

            categoryRepository.Delete(category);
            return true;
        }

        public bool RestaurantExists(int restaurantId)
        {
            return restaurantService.GetById(restaurantId) != null;
        }

        public bool NameExists(string name, int restaurantId, int? excludedId = null)
        {
            return categoryRepository.NameExists(NormalizeName(name), restaurantId, excludedId);
        }

        public bool HasProducts(int categoryId)
        {
            return categoryRepository.HasProducts(categoryId);
        }

        private static string NormalizeName(string name)
        {
            return name.Trim();
        }

        private static CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                RestaurantId = category.RestaurantId
            };
        }
    }
}
