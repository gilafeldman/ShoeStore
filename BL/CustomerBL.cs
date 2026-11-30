using AutoMapper;
using BL.MappingProfiles;
using DAL;
using DTO;
using Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace BL
{
    public class CustomerBL
    {
        private static readonly IMapper mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<CustomerMappingProfile>();
        }, NullLoggerFactory.Instance).CreateMapper();

        private readonly CustomerDAL dal = new CustomerDAL();

        public List<CustomerDTO>? GetAll()
        {
            List<Customer>? customers = dal.GetAll();
            if (customers == null)
                return null;

            return mapper.Map<List<CustomerDTO>>(customers);
        }

        public CustomerDTO? GetById(int id)
        {
            Customer? customer = dal.GetById(id);
            if (customer == null)
                return null;

            return mapper.Map<CustomerDTO>(customer);
        }

        public bool Add(CustomerDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                return false;

            Customer customer = mapper.Map<Customer>(dto);
            customer.CustomerID = 0;
            return dal.Add(customer);
        }

        public bool Update(int id, CustomerDTO dto)
        {
            dto.Id = id;
            Customer customer = mapper.Map<Customer>(dto);
            return dal.Update(customer);
        }

        public bool Delete(int id)
        {
            return dal.Delete(id);
        }
    }
}
