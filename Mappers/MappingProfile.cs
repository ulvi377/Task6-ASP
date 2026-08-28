using AutoMapper;
using Task6.Dtos;
using Task6.Entities;

namespace Task6.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Car, CarDto>();

            CreateMap<CarAddDto, Car>();

            CreateMap<Car, CarExtendDto>()
                .ForMember(d => d.Age,
                opt => opt.MapFrom<CarAgeResolver>());
        }
    }
}
