using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Task6.Entities;

namespace Task6.Data
{
    public class CarDBContext:IdentityDbContext<ApplicationUser>
    {
        public CarDBContext(DbContextOptions<CarDBContext> options)
            :base(options)
        {

        }

        public DbSet<Car> Cars { get; set; }

    }
}
