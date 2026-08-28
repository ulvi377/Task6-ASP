using AutoMapper;
using Task6.Dtos;
using Task6.Entities;
using Task6.Services.Abstract;

namespace Task6.Mappers
{
    public class CarAgeResolver : IValueResolver<Car, CarExtendDto, int>
    {
        private readonly ICarService _carService;

        public CarAgeResolver(ICarService carService)
        {
            _carService = carService;
        }

        public int Resolve(Car source, CarExtendDto destination, int destMember, ResolutionContext context)
        {
            return _carService.GetCarAge(source);
        }
    }
}
