using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet("restaurant/{restaurantId}")]
        public IActionResult GetByRestaurant(int restaurantId)
        {
            if (!categoryService.RestaurantExists(restaurantId))
            {
                return NotFound();
            }

            return Ok(categoryService.GetByRestaurantId(restaurantId));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            CategoryDto? category = categoryService.GetById(id);
            if(category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateCategoryDto categoryDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            if (!categoryService.RestaurantExists(restaurantId.Value))
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            if (categoryService.NameExists(categoryDto.Name, restaurantId.Value))
            {
                return Conflict("Ya existe una categoría con ese nombre en el restaurante.");
            }

            CategoryDto? category = categoryService.Create(restaurantId.Value, categoryDto);
            if (category == null)
            {
                return BadRequest("No se pudo crear la categoría.");
            }

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateCategoryDto categoryDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            CategoryDto? existingCategory = categoryService.GetById(id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            if (existingCategory.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            if (categoryService.NameExists(categoryDto.Name, restaurantId.Value, id))
            {
                return Conflict("Ya existe una categoría con ese nombre en el restaurante.");
            }

            bool updated = categoryService.Update(id, restaurantId.Value, categoryDto);
            if (!updated)
            {
                return BadRequest("No se pudo actualizar la categoría.");
            }

            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            CategoryDto? category = categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            if (category.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            if (categoryService.HasProducts(id))
            {
                return Conflict("No se puede eliminar la categoría porque contiene productos.");
            }

            bool deleted = categoryService.Delete(id, restaurantId.Value);
            if (!deleted)
            {
                return BadRequest("No se pudo eliminar la categoría.");
            }

            return NoContent();
        }

        private int? GetAuthenticatedRestaurantId()
        {
            string? claimValue = User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claimValue, out int restaurantId))
            {
                return restaurantId;
            }
            return null;
        }
    }
}