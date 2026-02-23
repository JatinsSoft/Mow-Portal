using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Login
{
    public interface ICommonApi
    {
        [Post("/api/login/resetpassword")]
        Task<ServiceOperationResult<bool>> ResetPassword(ResetPasswordRequest ResetPasswordRequest);

        [Post("/api/login/forgetpassword")]
        Task<ServiceOperationResult<bool>> ForgetPassword(UserEmailRequest UserEmailRequest);

        [Post("/api/login/generateloginotp")]
        Task<ServiceOperationResult<UserLoginOtpResponse>> GenerateLoginOtp(UserEmailRequest UserEmailRequest);

        [Post("/api/login/firstpasswordcheck")]
        Task<ServiceOperationResult<bool>> FirstPasswordCheck(string EmailId);
    }
}