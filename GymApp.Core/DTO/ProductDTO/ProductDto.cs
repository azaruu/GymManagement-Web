using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymApp.Core.DTO.ProductDTO
{
    public class ProductDto
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ProductPrice { get; set; }

        [Required]
        public string Brand { get; set; } = string.Empty;

        [JsonIgnore]
        public IFormFile? ImageFile { get; set; }

        public string? ImageUrl { get; set; }
    }
}
