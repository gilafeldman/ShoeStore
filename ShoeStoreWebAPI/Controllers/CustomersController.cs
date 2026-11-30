using BL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ShoeStoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerBL bl = new CustomerBL();

        [HttpGet]
        public IEnumerable<CustomerDTO>? Get()
        {
            return bl.GetAll();
        }

        [HttpGet("{id}")]
        public CustomerDTO? Get(int id)
        {
            return bl.GetById(id);
        }

        [HttpPost]
        public bool Post([FromBody] CustomerDTO value)
        {
            return bl.Add(value);
        }

        [HttpPut("{id}")]
        public bool Put(int id, [FromBody] CustomerDTO value)
        {
            return bl.Update(id, value);
        }

        [HttpDelete("{id}")]
        public bool Delete(int id)
        {
            return bl.Delete(id);
        }
    }
}
