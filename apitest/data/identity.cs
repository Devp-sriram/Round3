using Microsoft.EntityFrameworkCore;
using apitest.Models;
namespace apitest.data
{
    public class identity:DbContext
    {
        public identity(DbContextOptions<identity> options) : base(options) { 
        
        }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<OrderType> OrderTypes { get; set; }
        public DbSet<OrderStatus> OrderStatus { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<PaymentType> PaymentType {  get; set; }

        public DbSet<Transaction> Transaction { get; set; }

    }
}
