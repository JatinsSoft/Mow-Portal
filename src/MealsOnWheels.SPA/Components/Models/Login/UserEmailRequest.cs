using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.SPA.Components.Models.Login
{
    public class UserEmailRequest
    {
        [Required(ErrorMessage = "Email Id is mandatory.")]
        [EmailAddress(ErrorMessage = "Email Id is invalid.")]
        public string EmailId { get; set; } = string.Empty;
    }
}