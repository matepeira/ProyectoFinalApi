using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantService restaurantService;

        public RestaurantsController(IRestaurantService restaurantService)
        {
            this.restaurantService = restaurantService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(restaurantService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            RestaurantDto? restaurant = restaurantService.GetById(id);
            return restaurant == null ? NotFound() : Ok(restaurant);
        }

        [HttpPost]
        public IActionResult Create(CreateRestaurantDto restaurantDto)
        {
            RestaurantDto? restaurant = restaurantService.Create(restaurantDto);
            if (restaurant == null)
            {
                return Conflict("El email ya está registrado.");
            }

            return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant);
        }

        [Authorize]
        [HttpPut]
        public IActionResult Update(UpdateRestaurantDto restaurantDto)
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            if (restaurantService.Update(restaurantId, restaurantDto))
            {
                return NoContent();
            }

            if (restaurantService.GetById(restaurantId) == null)
            {
                return NotFound();
            }

            return Conflict("El email ya está registrado por otro restaurante.");
        }

        [Authorize]
        [HttpDelete]
        public IActionResult Delete()
        {
            if (!TryGetAuthenticatedRestaurantId(out int restaurantId))
            {
                return Unauthorized();
            }

            return restaurantService.Delete(restaurantId) ? NoContent() : NotFound();
        }

        private bool TryGetAuthenticatedRestaurantId(out int restaurantId)
        {
            string? claimValue = User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimValue, out restaurantId);
        }
    }
}
