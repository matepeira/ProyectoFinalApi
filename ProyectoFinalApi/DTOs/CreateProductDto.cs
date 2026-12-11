using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede superar los 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Price { get; set; }

        public bool IsFavorite { get; set; }

        [Range(typeof(decimal), "0", "100", ErrorMessage = "El descuento debe estar entre 0 y 100.")]
        public decimal DiscountPercentage { get; set; }

        public bool HasHappyHour { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La categoría debe ser válida.")]
        public int CategoryId { get; set; }
    }
}
