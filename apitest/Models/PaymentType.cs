using System.ComponentModel.DataAnnotations;

namespace apitest.Models
{
    public class PaymentType
    {
        [Key]
        public int Id { get; set; }

        public String? Name { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; }
    }
}
