using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Product
    {
        public int ProductID { get; set; }

        public int CategoryID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Category? Category { get; set; }

        public int TypeID { get; set; }
        [ForeignKey(nameof(TypeID))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual ProductType? ProductType { get; set; }

        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ProductDescription { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [Precision(10, 2)]
        public decimal? OldPrice { get; set; }

        public DateTime DateUpdate { get; set; }

        public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
