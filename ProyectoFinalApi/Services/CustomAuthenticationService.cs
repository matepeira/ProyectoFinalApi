using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ProyectoFinalApi.DTOs;
using ProyectoFinalApi.Models;
using ProyectoFinalApi.Repositories;

namespace ProyectoFinalApi.Services
{
    public class CustomAuthenticationService : ICustomAuthenticationService
    {
        private readonly IRestaurantRepository restaurantRepository;
        private readonly IConfiguration configuration;

        public CustomAuthenticationService(IRestaurantRepository restaurantRepository, IConfiguration configuration)
        {
            this.restaurantRepository = restaurantRepository;
            this.configuration = configuration;
        }

        public string? Authenticate(CredentialsDtoRequest credentials)
        {
            string email = credentials.Email.Trim().ToLowerInvariant();
            Restaurant? restaurant = restaurantRepository.GetByEmail(email);
            if (restaurant == null || restaurant.Password != credentials.Password)
            {
                return null;
            }

            string secret = configuration["Authentication:SecretForKey"]!;
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));
            SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            List<Claim> claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, restaurant.Id.ToString()),
                new Claim(ClaimTypes.Role, "Restaurant")
            };

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: configuration["Authentication:Issuer"],
                audience: configuration["Authentication:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: signingCredentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
