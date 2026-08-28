using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task6.Dtos;
using Task6.Entities;
using Task6.Models;
using Task6.Services.Abstract;

namespace Task6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;
        private readonly IMapper _mapper;

        public CarsController(ICarService carService, IMapper mapper)
        {
            _carService = carService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CarDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? vendor = null,
            [FromQuery] string? model = null,
            [FromQuery] int? minYear = null,
            [FromQuery] int? maxYear = null,
            [FromQuery] double? minEngine = null,
            [FromQuery] double? maxEngine = null)
        {
            if (page < 1)
                return BadRequest(new { message = "page 1-dən kiçik ola bilməz." });

            if (pageSize < 1 || pageSize > 100)
                return BadRequest(new { message = "pageSize 1-100 aralığında olmalıdır." });

            if (minYear.HasValue && maxYear.HasValue && minYear > maxYear)
                return BadRequest(new { message = "minYear maxYear-dan böyük ola bilməz." });

            if (minEngine.HasValue && maxEngine.HasValue && minEngine > maxEngine)
                return BadRequest(new { message = "minEngine maxEngine-dən böyük ola bilməz." });

            var result = await _carService.GetAll(
                page, pageSize, vendor, model,
                minYear, maxYear, minEngine, maxEngine);

            var dtoResult = new PagedResult<CarDto>
            {
                items = _mapper.Map<List<CarDto>>(result.items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            };

            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CarDto>> GetById(int id)
        {
            var car = await _carService.Get(id);

            if (car == null)
                return NotFound(new { message = $"Id={id} olan maşın tapılmadı." });

            return Ok(_mapper.Map<CarDto>(car));
        }

        [HttpPost]
        public async Task<ActionResult<CarExtendDto>> Create([FromBody] CarAddDto dto)
        {
            var car = _mapper.Map<Car>(dto);
            var createdCar = await _carService.Add(car);
            var result = _mapper.Map<CarExtendDto>(createdCar);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdCar.Id },
                result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CarUpdateDto dto)
        {
            var car = await _carService.Get(id);

            if (car == null)
                return NotFound(new { message = $"Id={id} olan maşın tapılmadı." });

            car.Model = dto.Model;
            car.Vendor = dto.Vendor;
            car.Engine = dto.Engine;
            car.Year = dto.Year;

            await _carService.Update(car);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carService.Get(id);

            if (car == null)
                return NotFound(new { message = $"Id={id} olan maşın tapılmadı." });

            await _carService.Delete(car);

            return NoContent();
        }

        [HttpGet("{id:int}/extend")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CarExtendDto>> GetExtend(int id)
        {
            var car = await _carService.Get(id);

            if (car == null)
                return NotFound();

            return Ok(_mapper.Map<CarExtendDto>(car));
        }

        [HttpGet("extend")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<IEnumerable<CarExtendDto>>> GetExtendAll()
        {
            var cars = await _carService.Get();
            return Ok(_mapper.Map<IEnumerable<CarExtendDto>>(cars));
        }
    }
}
