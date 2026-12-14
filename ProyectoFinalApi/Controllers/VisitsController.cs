using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VisitsController : ControllerBase
    {
        private readonly IRestaurantVisitService restaurantVisitService;
        private readonly IRestaurantService restaurantService;

        public VisitsController(
            IRestaurantVisitService restaurantVisitService,
            IRestaurantService restaurantService)
        {
            this.restaurantVisitService = restaurantVisitService;
            this.restaurantService = restaurantService;
        }

        [HttpGet("report")]
        public IActionResult GetReport()
        {
            string? claimValue = User.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(claimValue, out int restaurantId))
            {
                return Unauthorized();
            }

            if (restaurantService.GetById(restaurantId) == null)
            {
                return NotFound("El restaurante autenticado no existe.");
            }

            RestaurantVisitReportDto report = restaurantVisitService.GetReport(restaurantId);
            return Ok(report);
        }
    }
}