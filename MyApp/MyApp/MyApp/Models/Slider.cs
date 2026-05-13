using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class Slider
    {
        [Key]
        public int SliderId { get; set; }

        public string? SliderImagePath { get; set; }

        

        [Required]
        public int DisplayOrderNo { get; set; }

        [NotMapped]
        public IFormFile? SliderImage { get; set; }

    }
}

