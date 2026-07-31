using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apitest.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("OrderId")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int Amount { get; set; }

        [ForeignKey("PaymentTypeId")]
        public int PaymentTypeId { get; set; }
        public virtual PaymentType PaymentType { get; set; }

        public DateOnly TransDate { get; set; }

        public DateTime TransDateTime { get; set; }

        public bool IsRefunded { get; set; }
    }
}
