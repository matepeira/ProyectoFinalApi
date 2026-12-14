using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly IRestaurantService restaurantService;
        private readonly ICategoryService categoryService;
        private readonly IRestaurantVisitService restaurantVisitService;

        public ProductsController(
            IProductService productService,
            IRestaurantService restaurantService,
            ICategoryService categoryService,
            IRestaurantVisitService restaurantVisitService)
        {
            this.productService = productService;
            this.restaurantService = restaurantService;
            this.categoryService = categoryService;
            this.restaurantVisitService = restaurantVisitService;
        }

        [HttpGet("restaurant/{restaurantId}")]
        public IActionResult GetByRestaurant(int restaurantId, [FromQuery] int? categoryId = null)
        {
            if (restaurantService.GetById(restaurantId) == null)
            {
                return NotFound("El restaurante no existe.");
            }

            if (categoryId.HasValue)
            {
                CategoryDto? category = categoryService.GetById(categoryId.Value);
                if (category == null)
                {
                    return NotFound("La categoría no existe.");
                }

                if (category.RestaurantId != restaurantId)
                {
                    return BadRequest("La categoría no pertenece al restaurante seleccionado.");
                }
            }

            List<ProductDto> products = productService.GetByRestaurantId(restaurantId, categoryId);
            if (!categoryId.HasValue)
            {
                restaurantVisitService.RegisterVisit(restaurantId);
            }

            return Ok(products);
        }

        [HttpGet("category/{categoryId}")]
        public IActionResult GetByCategory(int categoryId)
        {
            if (categoryService.GetById(categoryId) == null)
            {
                return NotFound("La categoría no existe.");
            }

            return Ok(productService.GetByCategoryId(categoryId));
        }

        [HttpGet("favorites")]
        public IActionResult GetFavorites([FromQuery] int? restaurantId = null)
        {
            if (restaurantId.HasValue && restaurantService.GetById(restaurantId.Value) == null)
            {
                return NotFound("El restaurante no existe.");
            }

            return Ok(productService.GetFavorites(restaurantId));
        }

        [HttpGet("discounts")]
        public IActionResult GetDiscounts([FromQuery] int? restaurantId = null)
        {
            if (restaurantId.HasValue && restaurantService.GetById(restaurantId.Value) == null)
            {
                return NotFound("El restaurante no existe.");
            }

            return Ok(productService.GetPromotions(restaurantId));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateProductDto productDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            if (restaurantService.GetById(restaurantId.Value) == null)
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            CategoryDto? category = categoryService.GetById(productDto.CategoryId);
            if (category == null)
            {
                return NotFound("La categoría no existe.");
            }

            if (category.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            ProductDto? product = productService.Create(restaurantId.Value, productDto);
            if (product == null)
            {
                return BadRequest("No se pudo crear el producto.");
            }

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateProductDto productDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            ProductDto? existingProduct = productService.GetById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            if (existingProduct.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            CategoryDto? category = categoryService.GetById(productDto.CategoryId);
            if (category == null)
            {
                return NotFound("La categoría no existe.");
            }

            if (category.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            bool updated = productService.Update(id, restaurantId.Value, productDto);
            if (!updated)
            {
                return BadRequest("No se pudo actualizar el producto.");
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

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            bool deleted = productService.Delete(id, restaurantId.Value);
            if (!deleted)
            {
                return BadRequest("No se pudo eliminar el producto.");
            }

            return NoContent();
        }

        [Authorize]
        [HttpPut("increase-prices")]
        public IActionResult IncreasePrices(IncreasePricesDto increasePricesDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            if (restaurantService.GetById(restaurantId.Value) == null)
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            bool increased = productService.IncreasePrices(restaurantId.Value, increasePricesDto.Percentage);
            if (!increased)
            {
                return BadRequest("El aumento genera precios fuera del rango permitido.");
            }

            return NoContent();
        }

        [Authorize]
        [HttpPut("{id}/discount")]
        public IActionResult UpdateDiscount(int id, UpdateProductDiscountDto productDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            bool updated = productService.UpdateDiscount(id, restaurantId.Value, productDto);
            if (!updated)
            {
                return BadRequest("No se pudo actualizar el descuento.");
            }

            return NoContent();
        }

        [Authorize]
        [HttpPut("{id}/happy-hour")]
        public IActionResult UpdateHappyHour(int id, UpdateProductHappyHourDto productDto)
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId.Value)
            {
                return Forbid();
            }

            bool updated = productService.UpdateHappyHour(id, restaurantId.Value, productDto);
            if (!updated)
            {
                return BadRequest("No se pudo actualizar el estado de happy hour.");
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
