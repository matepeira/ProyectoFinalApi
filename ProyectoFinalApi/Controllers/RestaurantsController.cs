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
            if (restaurant == null)
            {
                return NotFound();
            }

            return Ok(restaurant);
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
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            if (restaurantService.Update(restaurantId.Value, restaurantDto))
            {
                return NoContent();
            }

            if (restaurantService.GetById(restaurantId.Value) == null)
            {
                return NotFound();
            }

            return Conflict("El email ya está registrado por otro restaurante.");
        }

        [Authorize]
        [HttpDelete]
        public IActionResult Delete()
        {
            int? restaurantId = GetAuthenticatedRestaurantId();
            if (restaurantId == null)
            {
                return Unauthorized();
            }

            bool deleted = restaurantService.Delete(restaurantId.Value);
            if (!deleted)
            {
                return NotFound();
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