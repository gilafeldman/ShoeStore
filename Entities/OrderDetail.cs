using Microsoft.EntityFrameworkCore;

namespace Entities
{
    [PrimaryKey(nameof(OrderID), nameof(VariantID))]
    public class OrderDetail
    {
        public int OrderID { get; set; }
        public virtual Order? Order { get; set; }

        public int VariantID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual ProductVariant? Variant { get; set; }

        public int Quantity { get; set; }

        [Precision(10, 2)]
        public decimal UnitPrice { get; set; }
    }
}
