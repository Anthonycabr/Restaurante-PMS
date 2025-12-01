using RestaurantPMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using RestaurantPMS.Models.RestaurantInventorySystem.Models;

namespace RestaurantPMS.Service
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Table> Table { get; set; }

        public DbSet<Product>Products { get; set; }  // esto es el menu

        public DbSet<Producto> Producto { get; set; }// esto es son los ingredientes del inventario


        public DbSet<RawProduct> RawProducts { get; set; }

		public DbSet<ProductIngredient> ProductIngredients { get; set; }

		//    public DbSet<IngredientInProductsDTO> IngredientInProductsDTO { get; set; }
		public DbSet<Ingredient> Ingredients { get; set; }

        public DbSet<Order> Orders{ get; set; }

      //  public DbSet<OrderProduct> OrderProduct { get; set; }
        //      public DbSet<Billing> Billing { get; set; }
        //      public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Clients> Clients { get; set; }

        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Employee> Employee { get; set; }
        //      public DbSet<Typing> Typing { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         //   modelBuilder.Entity<Table>().ToTable("Table");



            modelBuilder.Entity<Recipe>()
       .Property(r => r.RequiredQuantity)
       .HasPrecision(18, 4); // 18 dígitos en total, 4 después del punto decimal

            base.OnModelCreating(modelBuilder);



        }
    }
}