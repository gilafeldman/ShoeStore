using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CustomerDAL
    {
        public List<Customer>? GetAll()
        {
            try
            {
                using ShoeStoreDBContext ctx = new ShoeStoreDBContext();
                return ctx.Customers
                    .Include(c => c.City)
                    .Include(c => c.Orders)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return null;
            }
        }

        public Customer? GetById(int id)
        {
            try
            {
                using ShoeStoreDBContext ctx = new ShoeStoreDBContext();
                return ctx.Customers
                    .Include(c => c.City)
                    .Include(c => c.Orders)
                    .FirstOrDefault(c => c.CustomerID == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return null;
            }
        }

        public bool Add(Customer customer)
        {
            try
            {
                using ShoeStoreDBContext ctx = new ShoeStoreDBContext();
                ctx.Customers.Add(customer);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return false;
            }
        }

        public bool Update(Customer customer)
        {
            try
            {
                using ShoeStoreDBContext ctx = new ShoeStoreDBContext();
                ctx.Customers.Attach(customer);
                ctx.Entry(customer).State = EntityState.Modified;
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using ShoeStoreDBContext ctx = new ShoeStoreDBContext();
                Customer? customer = ctx.Customers.Find(id);
                if (customer == null)
                    return false;

                ctx.Customers.Remove(customer);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return false;
            }
        }
    }
}
