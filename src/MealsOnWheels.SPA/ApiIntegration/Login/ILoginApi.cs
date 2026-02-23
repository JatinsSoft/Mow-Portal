using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using Refit;

namespace MealsOnWheels.SPA.ApiIntegration.Login
{
    public interface ILoginApi
    {
        [Post("/api/login")]
        Task<ServiceOperationResult<UserLoginOtpResponse>> Login(LoginModelDto LoginModel);

        [Post("/api/login/ldaplogin")]
        Task<ServiceOperationResult<UserLoginOtpResponse>> LdapLogin(LoginModelDto LoginModel);

        [Post("/api/login/getldapuserdetail")]
        Task<ServiceOperationResult<string>> GetLDAPUserDetail(string UserName);
        [Post("/api/login/refreshToken")]
        Task<ServiceOperationResult<string>> refreshToken(string refreshToken, string EmailId);

        [Post("/api/login/GetSSOUserDetails")]
        Task<ServiceOperationResult<UserLoginOtpResponse>> GetSSOUserDetails(string email);
    }
}