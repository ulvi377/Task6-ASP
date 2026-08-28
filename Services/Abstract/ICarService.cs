using Task6.Entities;
using Task6.Models;

namespace Task6.Services.Abstract
{
    public interface ICarService
    {
        Task<List<Car>> Get();
        Task<PagedResult<Car>> GetAll(
            int page,
            int pageSize,
            string? vendor = null,
            string? model = null,
            int? minYear = null,
            int? maxYear = null,
            double? minEngine = null,
            double? maxEngine = null);
        Task<Car?> Get(int id);
        Task<bool> Delete(Car car);
        Task<Car> Update(Car car);
        Task<Car> Add(Car car);
        int GetCarAge(Car car);
    }
}
