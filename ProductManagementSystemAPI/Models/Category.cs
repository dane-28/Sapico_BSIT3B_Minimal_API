// Models/Category.cs
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductManagementAPI.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Description { get; set; }

        // Navigation Property - JsonIgnore prevents cycle
        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}