using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MyApp.Models
{
    [Table("Lesson")]
    public class Lesson
    {
        [Key]

        public int LessonId { set; get; }
        [Required]
        public string? LessonTitle { set; get; }

        [Required]
        public string? LessonDescription { set; get; }

       // [Required]

        public string? VideoPath { set; get; }

       // [Required]
        public string? DocumentPath { set; get; }

     


        [Required]
        public DateTime? CreatedAt { set;get; }

        //fk
        [Required]
        public string? CourseId { set; get; }

        [Required]

        public int? Id { set; get; }

        [NotMapped]
        public IFormFile? documentFile { set; get; }

        [NotMapped]
        public IFormFile? videoFile { set; get; }

        //Nav
        [ForeignKey("CourseId")]
        public Course? course { set; get; }

        [ForeignKey("Id")]
        public User? user { set; get; }
        
      

        

        
        



   

    }
}
