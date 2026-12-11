using Microsoft.AspNetCore.Mvc;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Services;

namespace ProyectoFinalApi.Controllers
{
    [ApiController]
    [Route("api/authentication")]
    public class AuthenticationController : ControllerBase
    {
        private readonly ICustomAuthenticationService authenticationService;

        public AuthenticationController(ICustomAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate(CredentialsDtoRequest credentials)
        {
            string? token = authenticationService.Authenticate(credentials);
            if (token == null)
            {
                return Unauthorized();
            }

            return Ok(new { token });
        }
    }
}
