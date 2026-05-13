using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class Subscription
    {
        [Key]
        public int SubscriptionId { get; set; }

        [Required]
        public string SubscriptionName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public int Price { get; set; }

        [Required]
        public int DurationInDays { get; set; }

        [Required]
        public string SubscriptionType { get; set; }

        //nav
        [ValidateNever]
        public List<SubSubScription>? subSubScriptions { get; set; }

        
    }
}
