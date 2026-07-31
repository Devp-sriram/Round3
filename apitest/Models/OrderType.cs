using System.ComponentModel.DataAnnotations;

namespace apitest.Models
{
    public class OrderType
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; }
    }
}
