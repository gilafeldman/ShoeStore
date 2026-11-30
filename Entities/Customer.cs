using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Customer
    {
        public int CustomerID { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? CustomerAddress { get; set; }

        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public int? CityID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual City? City { get; set; }

        public bool MailingApproval { get; set; }

        public int? ReferredByCustomerID { get; set; }
        [ForeignKey(nameof(ReferredByCustomerID))]
        [InverseProperty(nameof(ReferredCustomers))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Customer? ReferredByCustomer { get; set; }

        public virtual ICollection<Customer> ReferredCustomers { get; set; } = new List<Customer>();

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
