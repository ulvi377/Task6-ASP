using Task6.Entities;
using Task6.Models;
using Task6.Repository.Abstract;
using Task6.Services.Abstract;

namespace Task6.Services.Concrete
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<Car> Add(Car car)
        {
            var result = await _carRepository.Add(car);
            await _carRepository.SaveChanges();
            return result;
        }

        public async Task<bool> Delete(Car car)
        {
            await _carRepository.Delete(car);
            return await _carRepository.SaveChanges();
        }

        public async Task<List<Car>> Get()
        {
            return await _carRepository.Get();
        }

        public async Task<Car?> Get(int id)
        {
            return await _carRepository.Get(id);
        }

        public async Task<PagedResult<Car>> GetAll(
            int page,
            int pageSize,
            string? vendor = null,
            string? model = null,
            int? minYear = null,
            int? maxYear = null,
            double? minEngine = null,
            double? maxEngine = null)
        {
            return await _carRepository.GetAll(
                page, pageSize, vendor, model,
                minYear, maxYear, minEngine, maxEngine);
        }

        public int GetCarAge(Car car)
        {
            var difference = DateTime.Now.Year - car.Year;
            return difference > 0 ? difference : 0;
        }

        public async Task<Car> Update(Car car)
        {
            var result = await _carRepository.Update(car);
            await _carRepository.SaveChanges();
            return result;
        }
    }
}
