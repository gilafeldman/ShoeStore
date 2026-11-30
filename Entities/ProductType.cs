using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Index(nameof(TypeName), IsUnique = true)]
    public class ProductType
    {
        [Key]
        public int TypeID { get; set; }

        [MaxLength(50)]
        public string TypeName { get; set; } = string.Empty;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
