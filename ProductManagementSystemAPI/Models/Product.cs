// Models/Product.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ProductManagementAPI.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        // Navigation Properties - JsonIgnore prevents cycle
        [ForeignKey("CategoryId")]
        [JsonIgnore]
        public Category Category { get; set; } = null!;

        [ForeignKey("SupplierId")]
        [JsonIgnore]
        public Supplier Supplier { get; set; } = null!;
    }
}