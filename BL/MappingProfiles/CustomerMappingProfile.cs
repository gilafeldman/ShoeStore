using AutoMapper;
using DTO;
using Entities;

namespace BL.MappingProfiles
{
    internal class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            CreateMap<CustomerDTO, Customer>()
                .ForMember(dest => dest.CustomerID,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.City,
                    opt => opt.Ignore())
                .ForMember(dest => dest.ReferredByCustomer,
                    opt => opt.Ignore())
                .ForMember(dest => dest.ReferredCustomers,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Orders,
                    opt => opt.Ignore());

            CreateMap<Customer, CustomerDTO>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.CustomerID))
                .ForMember(dest => dest.CityName,
                    opt => opt.MapFrom(src => src.City != null ? src.City.CityName : null))
                .ForMember(dest => dest.OrdersCount,
                    opt => opt.MapFrom(src => src.Orders.Count));
        }
    }
}
