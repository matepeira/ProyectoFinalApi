using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class UpdateProductDiscountDto
    {
        [Required(ErrorMessage = "El descuento es obligatorio.")]
        [Range(typeof(decimal), "0", "100", ErrorMessage = "El descuento debe estar entre 0 y 100.")]
        public decimal? DiscountPercentage { get; set; }
    }
}
