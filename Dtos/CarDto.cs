using System.ComponentModel.DataAnnotations;

namespace Task6.Dtos
{
    public class CarDto
    {
        public int Id { get; set; }
        [Required]
        public string? Model { get; set; }
        [Required]
        public string? Vendor { get; set; }
    }
}
