using System.ComponentModel.DataAnnotations;

namespace Task6.Entities
{
    public class Car
    {
        public int Id { get; set; }
        [Required]
        public string? Model { get; set; }
        [Required]
        public string? Vendor { get; set; }
        public double Engine { get; set; }
        public int Year { get; set; }
    }
}
