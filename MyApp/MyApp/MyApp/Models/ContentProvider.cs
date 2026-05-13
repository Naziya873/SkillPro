using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class ContentProvider
    {
        [Key]
        public int CPId { get; set; }

        [Required]
        public string CPExperience { get; set; }

        
        [Required]
        //fk
        public int UserId { get; set; }
        [Required]
        public string SkillSet { get; set; }
        [Required]
        public string Education { get; set; }
        [Required]
     
        public DateTime DateOfCreation { get; set;  }

        //nav
        [ForeignKey("UserId")]
        public User? user { set; get; }

        [ValidateNever]
        public List<ContentProviderCourse> contentProviderCourses { get; set; }
        

    }
}
