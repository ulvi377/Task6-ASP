using Task6.Entities;
using Task6.Models;

namespace Task6.Repository.Abstract
{
    public interface ICarRepository
    {
        Task<List<Car>> Get();
        Task<Car?> Get(int id);
        Task Delete(Car car);
        Task<Car> Update(Car car);
        Task<Car> Add(Car car);
        Task<bool> SaveChanges();

        Task<PagedResult<Car>> GetAll(
            int page,
            int pageSize,
            string? vendor = null,
            string? model = null,
            int? minYear = null,
            int? maxYear = null,
            double? minEngine = null,
            double? maxEngine = null);
    }
}
