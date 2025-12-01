namespace RestaurantPMS.Models
{
    public class Order
    {
        public int Id { get; set; }


        // Prpiedad de navegación
        public Table Table { get; set; } = null!;
        public Product Product { get; set; }
        public int ProductId { get; set; }
        public DateTime CreatAt { get; set; }

        public string State { get; set; } = "pendiente";

        public string Name { get; set; }

        public string Waiter { get; set; }

        public string Quantity { get; set; }

        public int TableId { get; set; }

      //  public List<OrderProduct> OrderProducts { get; set; } = new();
    }
}
