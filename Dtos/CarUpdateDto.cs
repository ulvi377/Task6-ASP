using System.ComponentModel.DataAnnotations;

namespace Task6.Dtos
{
    public class CarUpdateDto
    {
        [Required]
        public string? Model { get; set; }

        [Required]
        public string? Vendor { get; set; }

        [Range(0.1, 20)]
        public double Engine { get; set; }

        [Range(1886, 2100)]
        public int Year { get; set; }
    }
}
