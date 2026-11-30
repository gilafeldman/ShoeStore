using Microsoft.EntityFrameworkCore;

namespace Entities
{
    public class Order
    {
        public int OrderID { get; set; }

        public int CustomerID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Customer? Customer { get; set; }

        public int EmployeeID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Employee? Employee { get; set; }

        public DateTime OrderDate { get; set; }

        public bool IsDelivery { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
