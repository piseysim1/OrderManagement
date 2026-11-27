using AutoMapper;
using OrderService.Types;
using OrderService.Models;

namespace OrderService.Config
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<OrderAdd, Order>().ReverseMap();
            CreateMap<OrderItemAdd, OrderItem>().ReverseMap();
            CreateMap<EditOrder, Order>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}
