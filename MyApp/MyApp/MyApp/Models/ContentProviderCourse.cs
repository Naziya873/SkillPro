using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MyApp.Models
{
    public class ContentProviderCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string ContentProviderCourseID { get; set; }

        [Required]
        //fk
        public int CpId { get; set; }

        //fk
        [Required]
        public string CourseId { set; get; }

        //nv
        [ForeignKey("CpId")]
        public ContentProvider? contentprovider { get; set; }

        [ForeignKey("CourseId")]
        public Course? course { get; set; }
        
       


    }
}
