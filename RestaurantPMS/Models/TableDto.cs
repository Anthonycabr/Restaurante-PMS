using System.ComponentModel.DataAnnotations;

namespace RestaurantPMS.Models
{
    public class TableDto
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "La capacidad es requerida")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "El número de mesa es requerido")]
        [MaxLength(20)]
        public string Number { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es requerido")]
        public string Status { get; set; } = string.Empty;

        public bool IsOccupied { get; set; }

    }
}
