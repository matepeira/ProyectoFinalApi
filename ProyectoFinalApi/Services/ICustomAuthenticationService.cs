using ProyectoFinalApi.DTOs;

namespace ProyectoFinalApi.Services
{
    public interface ICustomAuthenticationService
    {
        string? Authenticate(CredentialsDtoRequest credentials);
    }
}
