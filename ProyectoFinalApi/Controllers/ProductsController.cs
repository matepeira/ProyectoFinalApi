using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/products")]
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

        [HttpGet("restaurant/{restaurantId:int}")]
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

        [HttpGet("category/{categoryId:int}")]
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

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            ProductDto? product = productService.GetById(id);
            return product == null ? NotFound() : Ok(product);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateProductDto productDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            if (restaurantService.GetById(restaurantId) == null)
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            if (string.IsNullOrWhiteSpace(productDto.Name))
            {
                return BadRequest("El nombre del producto no puede estar vacío.");
            }

            CategoryDto? category = categoryService.GetById(productDto.CategoryId);
            if (category == null)
            {
                return NotFound("La categoría no existe.");
            }

            if (category.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            ProductDto? product = productService.Create(restaurantId, productDto);
            return product == null
                ? BadRequest("No se pudo crear el producto.")
                : CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateProductDto productDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            ProductDto? existingProduct = productService.GetById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            if (existingProduct.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(productDto.Name))
            {
                return BadRequest("El nombre del producto no puede estar vacío.");
            }

            CategoryDto? category = categoryService.GetById(productDto.CategoryId);
            if (category == null)
            {
                return NotFound("La categoría no existe.");
            }

            if (category.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            return productService.Update(id, restaurantId, productDto)
                ? NoContent()
                : BadRequest("No se pudo actualizar el producto.");
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            return productService.Delete(id, restaurantId)
                ? NoContent()
                : BadRequest("No se pudo eliminar el producto.");
        }

        [Authorize]
        [HttpPut("increase-prices")]
        public IActionResult IncreasePrices(IncreasePricesDto increasePricesDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            if (restaurantService.GetById(restaurantId) == null)
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            return productService.IncreasePrices(restaurantId, increasePricesDto.Percentage)
                ? NoContent()
                : BadRequest("El aumento genera precios fuera del rango permitido.");
        }

        [Authorize]
        [HttpPut("{id:int}/discount")]
        public IActionResult UpdateDiscount(int id, UpdateProductDiscountDto productDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            return productService.UpdateDiscount(id, restaurantId, productDto)
                ? NoContent()
                : BadRequest("No se pudo actualizar el descuento.");
        }

        [Authorize]
        [HttpPut("{id:int}/happy-hour")]
        public IActionResult UpdateHappyHour(int id, UpdateProductHappyHourDto productDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            ProductDto? product = productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.RestaurantId != restaurantId)
            {
                return Forbid();
            }

            return productService.UpdateHappyHour(id, restaurantId, productDto)
                ? NoContent()
                : BadRequest("No se pudo actualizar el estado de happy hour.");
        }

        private bool TryGetAuthenticatedRestaurantId(out int restaurantId)
        {
            string? claimValue = User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out restaurantId);
        }
    }
}
