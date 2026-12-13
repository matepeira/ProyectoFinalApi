using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class IncreasePricesDto
    {
        [Required(ErrorMessage = "El porcentaje de aumento es obligatorio.")]
        [Range(typeof(decimal), "0.0000000000000000000000000001", "100", ErrorMessage = "El porcentaje de aumento debe ser mayor que 0 y no superar el 100%.")]
        public decimal Percentage { get; set; }
    }
}
