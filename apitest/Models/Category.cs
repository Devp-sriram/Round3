using System.ComponentModel.DataAnnotations;

namespace apitest.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

        public DateTime ModifiedDateTime { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; }
    }
}
