using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class ShoeStoreDBContext : DbContext
    {
        public DbSet<City> Cities => Set<City>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ProductType> ProductTypes => Set<ProductType>();
        public DbSet<Color> Colors => Set<Color>();
        public DbSet<Size> Sizes => Set<Size>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (Environment.UserName == "WIN 11")
                {
                    optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ShoeStoreDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False");
                }
                else
                {
                    optionsBuilder.UseSqlServer("Data Source=library;Initial Catalog=ShoeStoreDB_YourName;User ID=tichnut;Password=1234;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True");
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            SeedData.Seed(modelBuilder);
        }
    }
}
