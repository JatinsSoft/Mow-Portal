using BlazorBootstrap;
using MealsOnWheels.SPA.CommonHelper;
using MealsOnWheels.SPA.Components.Models.Login;
using MealsOnWheels.SPA.OperationResult;
using MealsOnWheels.SPA.ApiIntegration.Login;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;

namespace MealsOnWheels.SPA.Components.Pages.Login.BaseClass
{
    public class UserVerificationBase : CommonLayoutComponentBase
    {
        [Inject] protected ICommonApi CommonApi { get; set; } = null!;
        [Inject] StateContainer<bool> IsFromLogin { get; set; } = null!;
        [Inject] StateContainer<UserLoginOtpResponse> UserLoginStateContainer { get; set; } = null!;
        ServiceOperationResult<UserLoginOtpResponse> UserLoginOtpResponse = new ServiceOperationResult<UserLoginOtpResponse>();
        protected UserEmailRequest UserEmailRequest = new();
        protected string tempOtpDisplay = string.Empty;
        protected string SendButtonText = "Send OTP";
        protected bool IsCountdownActive = false;
        private bool IsNewOtpGenerated = false;
        private Timer? Timer;
        private int Countdown = 0;

        // Bindable properties for each OTP digit
        protected string Otp1 = "", Otp2 = "", Otp3 = "", Otp4 = "", Otp5 = "", Otp6 = "";

        // References for each input to manage focus
        protected ElementReference Otp1Ref, Otp2Ref, Otp3Ref, Otp4Ref, Otp5Ref, Otp6Ref;

        protected override async Task OnInitializedAsync()
        {
            if (UserLoginStateContainer.Value != null)
            {
                UserEmailRequest.EmailId = UserLoginStateContainer.Value.EmailId;
                tempOtpDisplay = UserLoginStateContainer.Value.LoginOtp;
            }
            if (IsFromLogin.Value)
            {
                UpdateCountParams(true);
                StartCountdown();
            }

            await base.OnInitializedAsync();
        }

        protected void NavigateToLogin()
        {
            Navigation.NavigateTo(PageRouteTo.Login.GetDescription(), true);
        }

        //To moves focus to the next input field automatically
        protected async Task MoveNext(string ElementId, string nextElementId)
        {
            // Invoke the JavaScript function to set focus
            await TriggerJS.InvokeVoidAsync("setFocus", ElementId, nextElementId);
        }

        protected async Task HandleKeyDown(KeyboardEventArgs e, string ElementId, string previousElementId)
        {
            if (e.Key == "Backspace")
            {
                await TriggerJS.InvokeVoidAsync("HandleKeyDown", e, ElementId, previousElementId);
            }
        }

        protected async Task ValidateUserOtp()
        {
            //Concatenate the OTP digits
            string UserOtpInput = $"{Otp1}{Otp2}{Otp3}{Otp4}{Otp5}{Otp6}";

            //Validate the entered OTP
            if (IsFromLogin.Value &&
                ((UserOtpInput == UserLoginStateContainer.Value.LoginOtp && !IsNewOtpGenerated)
                || (UserOtpInput == UserLoginOtpResponse?.Payload?.LoginOtp && IsNewOtpGenerated))
                )
            {
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Success, $"OTP Validated.")));
                await Task.Delay(1000);
                // You can trigger the next action here (e.g., navigation or success message)
                NavigateToDashboard();
            }
            else
            {
                await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Incorrect OTP. Please enter the correct OTP.")));
            }
        }

        protected async Task ResendUserOtp()
        {
            IsNewOtpGenerated = true;
            UpdateCountParams(true);

            //Simulating OTP send API call
            UserLoginOtpResponse = await CommonApi.GenerateLoginOtp(UserEmailRequest);

            if (UserLoginOtpResponse.Success)
            {
                if (!string.IsNullOrWhiteSpace(UserLoginOtpResponse.SuccessMessage))
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Success, UserLoginOtpResponse.SuccessMessage)));
                }

                //TODO: Remove this line after Testing
                tempOtpDisplay = UserLoginOtpResponse.Payload?.LoginOtp ?? string.Empty;

                //Start countdown after OTP is sent
                StartCountdown();
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(UserLoginOtpResponse.Error))
                {
                    await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, UserLoginOtpResponse.Error)));
                }
            }
        }

        private void UpdateCountParams(bool IsCountStart)
        {
            //Start countdown when OTP is sent
            IsCountdownActive = IsCountStart;
            if (IsCountStart)
            {
                SendButtonText = "Sending OTP...";
            }
            else
            {
                SendButtonText = "Resend OTP";
            }
        }

        private void StartCountdown()
        {
            Countdown = Config.OtpConfiguration.ResendOtpDelay;

            //Formatting initial time as MM:SS
            string formattedCountdownTimer = FormatTime(Countdown);
            SendButtonText = $"{formattedCountdownTimer}";

            //Create a timer that triggers every second
            Timer = new Timer(Callback, null, 1000, 1000);
        }

        private void Callback(object? state)
        {
            InvokeAsync(() =>
            {
                if (Countdown > 0)
                {
                    Countdown--;
                    string formattedCountdownTimer = FormatTime(Countdown); //Format initial time as MM:SS
                    SendButtonText = $"{formattedCountdownTimer}";

                    //Explicitly forcing to refresh the UI
                    StateHasChanged();
                }
                else
                {
                    Reset();
                }
            });
        }

        private void Reset()
        {
            UpdateCountParams(false);

            //Stop the timer and Dispose
            Timer?.Dispose();

            //Explicitly notify to update the UI
            StateHasChanged();
        }

        private static string FormatTime(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            //Format the time as "MM:SS"
            return $"{minutes:D2}:{seconds:D2}";
        }

        protected void NavigateToDashboard()
        {
            Navigation.NavigateTo(PageRouteTo.Dashboard.GetDescription(), true);
        }
    }
}