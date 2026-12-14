using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet("restaurant/{restaurantId:int}")]
        public IActionResult GetByRestaurant(int restaurantId)
        {
            if (!categoryService.RestaurantExists(restaurantId))
            {
                return NotFound();
            }

            return Ok(categoryService.GetByRestaurantId(restaurantId));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            CategoryDto? category = categoryService.GetById(id);
            return category == null ? NotFound() : Ok(category);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateCategoryDto categoryDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
            {
                return BadRequest("El nombre de la categoría no puede estar vacío.");
            }

            if (!categoryService.RestaurantExists(restaurantId))
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            if (categoryService.NameExists(categoryDto.Name, restaurantId))
            {
                return Conflict("Ya existe una categoría con ese nombre en el restaurante.");
            }

            CategoryDto? category = categoryService.Create(restaurantId, categoryDto);
            return category == null
                ? BadRequest("No se pudo crear la categoría.")
                : CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateCategoryDto categoryDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            CategoryDto? existingCategory = categoryService.GetById(id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            if (existingCategory.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
            {
                return BadRequest("El nombre de la categoría no puede estar vacío.");
            }

            if (categoryService.NameExists(categoryDto.Name, restaurantId, id))
            {
                return Conflict("Ya existe una categoría con ese nombre en el restaurante.");
            }

            return categoryService.Update(id, restaurantId, categoryDto)
                ? NoContent()
                : BadRequest("No se pudo actualizar la categoría.");
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            CategoryDto? category = categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            if (category.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            if (categoryService.HasProducts(id))
            {
                return Conflict("No se puede eliminar la categoría porque contiene productos.");
            }

            return categoryService.Delete(id, restaurantId)
                ? NoContent()
                : BadRequest("No se pudo eliminar la categoría.");
        }

        private bool TryGetAuthenticatedRestaurantId(out int restaurantId)
        {
            string? claimValue = User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out restaurantId);
        }
    }
}
