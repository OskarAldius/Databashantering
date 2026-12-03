using System.Linq;
using System.Reflection.PortableExecutable;
using AutoMapper;
using Client.DTOs;
using Core.Entities;

namespace Client.Shared;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Customer, CustomersListDto>()
            .ForMember(dest => dest.Address, m => m.MapFrom(src => src.Addresses.First().AddressLine))
            .ForMember(dest => dest.PostalCode, m => m.MapFrom(src => src.Addresses.First().PostalCode.Code))
            .ForMember(dest => dest.City, m => m.MapFrom(src => src.Addresses.First().PostalCode.City.Name))
            .ForMember(dest => dest.Phone, m => m.MapFrom(src => src.Phone ?? "Saknas"));

    }
}
