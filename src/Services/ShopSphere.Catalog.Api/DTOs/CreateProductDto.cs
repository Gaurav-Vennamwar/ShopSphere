using System.ComponentModel.DataAnnotations;

namespace ShopSphere.Catalog.Api.DTOs
{
    public class CreateProductDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public string SKU { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
    }
}
