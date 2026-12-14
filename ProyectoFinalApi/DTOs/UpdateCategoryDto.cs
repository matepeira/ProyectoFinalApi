using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalApi.DTOs
{
    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la categoría no puede superar los 100 caracteres.")]
        public string Name { get; set; } = string.Empty;
    }
}
