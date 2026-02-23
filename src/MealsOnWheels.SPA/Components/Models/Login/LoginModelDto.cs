using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.SPA.Components.Models.Login
{
    public class LoginModelDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string EmailId { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}