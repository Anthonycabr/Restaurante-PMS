using System.ComponentModel.DataAnnotations;

namespace RestaurantPMS.Models
{
    public class OrderDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int TableId { get; set; }

        [Required]
        public DateTime CreatAt { get; set; }

        [Required, MaxLength(50)]
        public string State { get; set; } = "pendiente";

        [Required, MaxLength(150)]
        public string Name { get; set; } = "";

        [Required, MaxLength(150)]
        public string Waiter { get; set; } = "";

        // Quantity viene como string en tu modelo
        [Required, MaxLength(20)]
        public string Quantity { get; set; } = "";

    }
}
