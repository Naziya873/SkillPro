using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class CourseImage
    {
        [Key]
        public int CourseImageId { get; set; } // PK

       // [Required]
        public string CourseImagePath { get; set; }

        [Required] // FK
        public string CourseId { get; set; }

        [NotMapped]
        public IFormFile? courselogo { get; set; }
        // Navigation Property

        [ForeignKey("CourseId")]
        public Course? course { get; set; }

    }
}
