using System.ComponentModel.DataAnnotations;

namespace apitest.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? MobileNumber { get; set; }

        public string? Address { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;
    }
}
