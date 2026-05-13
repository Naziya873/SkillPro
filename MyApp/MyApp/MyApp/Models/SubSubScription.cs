using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class SubSubScription
    {
        [Key]
        public int SubSubScriptionId { get; set; }

        [Required]
        public int Id { get; set; }//Fk

        [Required]
        public int SubscriptionId { get; set; } //Fk

        [Required]
        public int PaymentId { get; set; }//Fk

        [Required]
        public DateTime DateOfSubscription { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public bool Status { get; set; }

        
        [ForeignKey("Id")]
        public User? user { get; set; }

        [ForeignKey("SubscriptionId")]
        public Subscription? subscription { get; set; }

        [ForeignKey("PaymentId")]
        public Payment? payments { get; set; }
    }
}
