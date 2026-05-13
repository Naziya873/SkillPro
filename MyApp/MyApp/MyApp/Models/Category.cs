using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { set; get; }

        [Required]
        public string CategoryName { set;get; }

        [Required]
        public string CategoryDescription { set;get; }

        [ValidateNever]
        public List<Course> courses { get; set; }
    }

}
