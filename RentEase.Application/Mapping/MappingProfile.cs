using AutoMapper;
using RentEase.Application.DTOs;
using RentEase.Domain.Entities;

namespace RentEase.Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Rental,RentalDto>().ReverseMap();
        }

      
    }
}
