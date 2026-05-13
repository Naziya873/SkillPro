using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int Id { get; set; }//FK

        [Required]
        public int Price { get; set; }

        [Required]
        public DateTime DateOfPayment { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public bool Status { get; set; }

        //nav

        [ForeignKey("Id")]
        public User? User { get; set; }
        [ValidateNever]
        public List<SubSubScription>? subSubscriptions { get; set; }

        //1 user many subscribers
        //many subcriber many subscriptions
        //many subscriptions many payments
        //1 payment 1 subscription

    }
}
