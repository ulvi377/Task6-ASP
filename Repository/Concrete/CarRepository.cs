using Microsoft.EntityFrameworkCore;
using Task6.Data;
using Task6.Entities;
using Task6.Models;
using Task6.Repository.Abstract;

namespace Task6.Repository.Concrete
{
    public class CarRepository : ICarRepository
    {
        private readonly CarDBContext _context;

        public CarRepository(CarDBContext context)
        {
            _context = context;
        }

        public async Task<Car> Add(Car car)
        {
            var createdCar = (await _context.Cars.AddAsync(car)).Entity;
            return createdCar;
        }

        public Task Delete(Car car)
        {
            _context.Cars.Remove(car);
            return Task.CompletedTask;
        }

        public async Task<List<Car>> Get()
        {
            return await _context.Cars
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Car?> Get(int id)
        {
            return await _context.Cars
                .AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == id);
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
            IQueryable<Car> query = _context.Cars.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(vendor))
                query = query.Where(c => c.Vendor != null && c.Vendor.Contains(vendor));

            if (!string.IsNullOrWhiteSpace(model))
                query = query.Where(c => c.Model != null && c.Model.Contains(model));

            if (minYear.HasValue)
                query = query.Where(c => c.Year >= minYear.Value);

            if (maxYear.HasValue)
                query = query.Where(c => c.Year <= maxYear.Value);

            if (minEngine.HasValue)
                query = query.Where(c => c.Engine >= minEngine.Value);

            if (maxEngine.HasValue)
                query = query.Where(c => c.Engine <= maxEngine.Value);

            var totalCount = await query.CountAsync();

            var cars = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Car>
            {
                items = cars,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<bool> SaveChanges()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<Car> Update(Car car)
        {
            var updatedCar = _context.Cars.Update(car).Entity;
            return Task.FromResult(updatedCar);
        }
    }
}
