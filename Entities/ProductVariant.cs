using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Index(nameof(ProductID), nameof(SizeID), nameof(ColorID), IsUnique = true)]
    public class ProductVariant
    {
        [Key]
        public int VariantID { get; set; }

        public int ProductID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Product? Product { get; set; }

        public int SizeID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Size? Size { get; set; }

        public int ColorID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Color? Color { get; set; }

        public int UnitInStock { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
