using System;
using System.ComponentModel.DataAnnotations;

namespace PortfolioBlogShowcase.Models
{
    public class ContactMessage
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Message is required"), DataType(DataType.MultilineText)]
        public string Message { get; set; }

        public DateTime SentOn { get; set; }
    }
}
