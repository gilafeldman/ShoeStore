namespace DTO
{
    public class CustomerDTO
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? CustomerAddress { get; set; }

        public string Phone { get; set; } = string.Empty;

        public int? CityID { get; set; }

        public string? CityName { get; set; }

        public bool MailingApproval { get; set; }

        public int? ReferredByCustomerID { get; set; }

        public int OrdersCount { get; set; }
    }
}
