using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Index(nameof(CityName), IsUnique = true)]
    public class City
    {
        public int CityID { get; set; }

        [MaxLength(50)]
        public string CityName { get; set; } = string.Empty;

        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
