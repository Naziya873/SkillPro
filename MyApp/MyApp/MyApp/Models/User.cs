using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Mobile { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]  
        public string Password { get; set; }

        public bool Status { get; set; }

        [Required] // FK
        public int RoleId { get; set; }

        // Navigation 
        public Role? role { get; set; }

        [ValidateNever]
        public List<ContentProvider>? contentProviders { set; get; }
        [ValidateNever]
        public List<Lesson>? lessons { set; get; }
        [ValidateNever]
        public List<Subscriber>? subscribers { set; get; }
        [ValidateNever]
        public List<SubSubScription> subsubscriptions { set; get; }
        [ValidateNever]
        public List<Payment> payment { set; get; }

        


    }
}
