using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class UpdateProductHappyHourDto
    {
        [Required(ErrorMessage = "El estado de happy hour es obligatorio.")]
        public bool? HasHappyHour { get; set; }
    }
}
