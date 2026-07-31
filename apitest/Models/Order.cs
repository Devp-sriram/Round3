using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apitest.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("CustomerId")]
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }


        [ForeignKey("OrderTypeId")]
        public int OrderTypeId { get; set; }
        public virtual OrderType OrderType { get; set; }


        [ForeignKey("OrderStatusId")]
        public int OrderStatusId { get; set; }
        public virtual OrderStatus OrderStatus { get; set; }

        public int BillAmount { get; set; }

        public int PaidAmount { get; set; }

        public int TotalTaxAmount { get; set; }

        public int DiscountAmount { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDateTime { get; set; } = DateTime.UtcNow;

        public String? CancelReason { get; set; } = null;

        public DateTime? DeliveryDate { get; set; } = null;
    }
}
