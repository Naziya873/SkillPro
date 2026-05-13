using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    
    public class Course
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [RegularExpression("^[A-Z]{3,3}[0-9]{3,3}$")]
        public string CourseId { set; get; } // Pk

        [Required]
        public string CourseName { set; get; }  


        [Required]
        public string CourseDescription { set; get; }


        [Required]
        public bool Status { set; get; }

        [Required]
        public int CategoryId { set; get; }//fk

        [ValidateNever]
        public List<Lesson>? lessons { get; set; }

        [ForeignKey("CategoryId")]
        public Category? category { get; set; }

        public CourseImage? courseImage { set; get; }
        [ValidateNever]
        public List<ContentProviderCourse> contentProviderCourses { get; set; }




    }
}
