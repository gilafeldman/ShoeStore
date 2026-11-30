using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    internal static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().HasData(
                new { CityID = 1, CityName = "אלעד" },
                new { CityID = 2, CityName = "בני ברק" },
                new { CityID = 3, CityName = "ירושלים" },
                new { CityID = 4, CityName = "פתח תקווה" },
                new { CityID = 5, CityName = "בית שמש" });

            modelBuilder.Entity<Category>().HasData(
                new { CategoryID = 1, CategoryName = "גברים" },
                new { CategoryID = 2, CategoryName = "נשים" },
                new { CategoryID = 3, CategoryName = "ילדים" });

            modelBuilder.Entity<ProductType>().HasData(
                new { TypeID = 1, TypeName = "נעלי שבת" },
                new { TypeID = 2, TypeName = "נעלי ספורט" },
                new { TypeID = 3, TypeName = "סנדלים" },
                new { TypeID = 4, TypeName = "מגפיים" });

            modelBuilder.Entity<Color>().HasData(
                new { ColorID = 1, ColorName = "שחור" },
                new { ColorID = 2, ColorName = "לבן" },
                new { ColorID = 3, ColorName = "חום" },
                new { ColorID = 4, ColorName = "כחול נייבי" });

            modelBuilder.Entity<Size>().HasData(
                new { SizeID = 1, SizeNumber = 30.0m },
                new { SizeID = 2, SizeNumber = 32.0m },
                new { SizeID = 3, SizeNumber = 37.0m },
                new { SizeID = 4, SizeNumber = 38.0m },
                new { SizeID = 5, SizeNumber = 39.0m },
                new { SizeID = 6, SizeNumber = 42.0m },
                new { SizeID = 7, SizeNumber = 43.0m },
                new { SizeID = 8, SizeNumber = 44.0m });

            modelBuilder.Entity<Employee>().HasData(
                new { EmployeeID = 1, FirstName = "שירה", LastName = "ישראלי", EmployeeAddress = "רבי עקיבא 12", CityID = 1, Phone = "0521112222" },
                new { EmployeeID = 2, FirstName = "יעל", LastName = "כהן", CityID = 2, Phone = "0503334444" });

            modelBuilder.Entity<Customer>().HasData(
                new { CustomerID = 1, FirstName = "רחלי", LastName = "שטרן", CustomerAddress = "חזון איש 10", Phone = "050412345", CityID = 1, MailingApproval = true },
                new { CustomerID = 2, FirstName = "אביגיל", LastName = "לוי", Phone = "052761234", CityID = 2, MailingApproval = false },
                new { CustomerID = 3, FirstName = "שרה", LastName = "גולדברג", CustomerAddress = "רש\"י 5", Phone = "054111222", CityID = 3, MailingApproval = true, ReferredByCustomerID = 1 });

            modelBuilder.Entity<Product>().HasData(
                new { ProductID = 1, CategoryID = 1, TypeID = 1, ProductName = "נעל שבת קלאסית", ProductDescription = "נעל עור שחורה לגברים", Price = 449.90m, DateUpdate = new DateTime(2026, 11, 1) },
                new { ProductID = 2, CategoryID = 2, TypeID = 1, ProductName = "נעל עקב נמוך", ProductDescription = "נעל נוחה ליום יום ולשבת", Price = 329.90m, OldPrice = 399.90m, DateUpdate = new DateTime(2026, 11, 10) },
                new { ProductID = 3, CategoryID = 3, TypeID = 2, ProductName = "נעל ספורט לילדים", Price = 189.90m, DateUpdate = new DateTime(2026, 11, 15) });

            modelBuilder.Entity<ProductVariant>().HasData(
                new { VariantID = 1, ProductID = 1, SizeID = 6, ColorID = 1, UnitInStock = 8 },
                new { VariantID = 2, ProductID = 1, SizeID = 7, ColorID = 1, UnitInStock = 5 },
                new { VariantID = 3, ProductID = 2, SizeID = 3, ColorID = 4, UnitInStock = 6 },
                new { VariantID = 4, ProductID = 2, SizeID = 4, ColorID = 1, UnitInStock = 4 },
                new { VariantID = 5, ProductID = 3, SizeID = 1, ColorID = 2, UnitInStock = 10 },
                new { VariantID = 6, ProductID = 3, SizeID = 2, ColorID = 2, UnitInStock = 7 });

            modelBuilder.Entity<Order>().HasData(
                new { OrderID = 1, CustomerID = 1, EmployeeID = 1, OrderDate = new DateTime(2026, 11, 20), IsDelivery = false },
                new { OrderID = 2, CustomerID = 1, EmployeeID = 2, OrderDate = new DateTime(2026, 11, 25), IsDelivery = true },
                new { OrderID = 3, CustomerID = 3, EmployeeID = 1, OrderDate = new DateTime(2026, 11, 27), IsDelivery = true });

            modelBuilder.Entity<OrderDetail>().HasData(
                new { OrderID = 1, VariantID = 1, Quantity = 1, UnitPrice = 449.90m },
                new { OrderID = 2, VariantID = 3, Quantity = 1, UnitPrice = 329.90m },
                new { OrderID = 2, VariantID = 5, Quantity = 2, UnitPrice = 189.90m },
                new { OrderID = 3, VariantID = 4, Quantity = 1, UnitPrice = 329.90m });
        }
    }
}
