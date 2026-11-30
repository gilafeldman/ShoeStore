using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? EmployeeAddress { get; set; }

        public int CityID { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual City? City { get; set; }

        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
