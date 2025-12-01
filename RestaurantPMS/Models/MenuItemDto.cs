using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RestaurantPMS.Models
{
    public class MenuItemDto
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [MaxLength(100, ErrorMessage = "La categoría no puede exceder los 100 caracteres.")]
        public string Category { get; set; } = "";

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Precision(18, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
        public decimal UnidPrice { get; set; }

        [Required(ErrorMessage = "Debe ingresar el stock disponible.")]
        [Precision(0,2)]
        public int Stock { get; set; }

        [MaxLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres.")]
        public string Description { get; set; } = "";

        //[MaxLength(100, ErrorMessage = "El nombre del archivo de imagen es demasiado largo.")]
        //public string ImageFileName { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
