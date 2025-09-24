using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymApp.Core.Entities
{
    public class ProductModel
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProductPrice { get; set; }

        public string Brand { get; set; } = string.Empty;

        // Stored file path
        public string? ImageFile { get; set; }
    }
}
