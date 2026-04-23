// Models/Supplier.cs
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductManagementAPI.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContactName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        // Navigation Property - JsonIgnore prevents cycle
        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}