using Microsoft.EntityFrameworkCore;

namespace Entities
{
    [Index(nameof(SizeNumber), IsUnique = true)]
    public class Size
    {
        public int SizeID { get; set; }

        [Precision(4, 1)]
        public decimal SizeNumber { get; set; }

        public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
