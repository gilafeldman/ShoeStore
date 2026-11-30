using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Index(nameof(ColorName), IsUnique = true)]
    public class Color
    {
        public int ColorID { get; set; }

        [MaxLength(30)]
        public string ColorName { get; set; } = string.Empty;

        public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
