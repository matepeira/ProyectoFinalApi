using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class UpdateProductDiscountDto
    {
        [Range(typeof(decimal), "0", "100", ErrorMessage = "El descuento debe estar entre 0 y 100.")]
        public decimal DiscountPercentage { get; set; }
    }
}
