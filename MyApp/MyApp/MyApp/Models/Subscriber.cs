using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class Subscriber
    {

        [Key]
        public int SubscriberId { get; set; }

        [Required]
        public int Id { get; set; }  //user id

        [Required]
        public string? Gender { get; set; }

        [Required]
        public DateTime JoinedOn { set; get; }

        [ForeignKey("Id")]
        public User? user { get; set; }

        


    }
}
