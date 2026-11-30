using DTO;
using System.Net;
using System.Net.Http.Json;

namespace ShoeStoreWPF
{
    public static class CustomerApi
    {
        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7188/")
        };

        public static async Task<List<CustomerDTO>> GetAllAsync()
        {
            HttpResponseMessage response = await client.GetAsync("api/Customers");
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == HttpStatusCode.NoContent)
                return new List<CustomerDTO>();

            List<CustomerDTO>? customers = await response.Content.ReadFromJsonAsync<List<CustomerDTO>>();
            return customers ?? new List<CustomerDTO>();
        }

        public static async Task<bool> AddAsync(CustomerDTO customer)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Customers", customer);
            if (!response.IsSuccessStatusCode)
                return false;

            return await response.Content.ReadFromJsonAsync<bool>();
        }
    }
}
