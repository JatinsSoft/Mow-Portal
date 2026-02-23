using MealsOnWheels.SPA.Components.Models.UserManagement;

namespace MealsOnWheels.SPA.Components.Models.Login
{
    public class UserLoginOtpResponse : UserEmailRequest
    {
        public string LoginOtp { get; set; } = null!;
        public string LoginToken { get; set; } = null!;
        public UserResponseData UserData { get; set; } = null!;
    }
}