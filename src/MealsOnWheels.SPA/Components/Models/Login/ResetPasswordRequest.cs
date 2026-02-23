using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.SPA.Components.Models.Login
{
    public class ResetPasswordRequest : UserEmailRequest
    {
        [DataType(DataType.Password)]
        [StringLength(int.MaxValue, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 12)]
        [CheckPassword]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "New Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}