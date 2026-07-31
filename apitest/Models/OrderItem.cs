using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apitest.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("OrderId")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int Quantity { get; set; }

        public int Price { get; set; }

        public int FreeQuantity { get; set; }

        [ForeignKey("ProductId")]
        public int ProductId { get; set; }  
        public virtual Product Product { get; set; }

        [ForeignKey("CategoryId")]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public string? ItemStatus { get; set; }

        public int TotalPrice { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDateTime { get; set; } = DateTime.UtcNow;

    }
}
