using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Entities;

namespace BarberShop.Application.Mapping;

public class AutoMapping : Profile
{
    public AutoMapping()
    {
        RequestToEntity();
        EntityToResponse();
    }

    private void RequestToEntity()
    {
        CreateMap<RequestServiceRequestJson, ServiceRequest>();

        CreateMap<RequestRegisterUserJson, User>()
            .ForMember(dest => dest.Password, config => config.Ignore());
    }

    private void EntityToResponse()
    {
        CreateMap<ServiceRequest, ResponseRegisteredServiceRequestJson>();
        CreateMap<ServiceRequest, ResponseShortServiceRequestJson>();
        CreateMap<ServiceRequest, ResponseServiceRequestJson>();

        CreateMap<User, ResponseUserJson>();
    }
}
