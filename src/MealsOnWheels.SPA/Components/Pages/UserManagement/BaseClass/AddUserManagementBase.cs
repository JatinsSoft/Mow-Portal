using MealsOnWheels.SPA.CommonHelper;
using Microsoft.AspNetCore.Components;
using static MealsOnWheels.SPA.CommonHelper.CommonEnums;
using BlazorBootstrap;
using MealsOnWheels.SPA.Components.Pages.Common;
using MealsOnWheels.SPA.Services;
using MealsOnWheels.SPA.Components.Models.UserManagement;
namespace MealsOnWheels.SPA.Components.Pages.UserManagement.BaseClass
{
    public class AddUserManagementBase: UserManagementBase
    {
        [Parameter] public int? ViewOnly { get; set; }
        [Inject] protected IEntityTransferService transferService { get; set; } = default!;
        protected UserDetailsData userData = new();
        protected bool userViewOnly = false;
        protected long applicationId = 0;
        protected string actionButtonVisibleCss = "";
        protected new CustomDialog? confirmDialogRef;
        protected bool showPasswordModal = false;
        protected long selectedRoleId = 0;
        protected CustomDialog? confirmationDialog;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            isAuthorized = HasPermission(PermissionEnums.ReadWrite.GetDescription(), ModuleSectionEnums.UserManagement.GetDescription());
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                try
                {
                    LoadingService.ShowLoader();

                    UserDetailsData? selectedUserRecord = await transferService.GetAsync<UserDetailsData>();

                    if (selectedUserRecord != null)
                    {
                        applicationId = selectedUserRecord.Id;
                    }

                    if (ViewOnly != null)
                    {
                        userViewOnly = ViewOnly.Value == 1;
                    }
                    if (userViewOnly)
                    {
                        actionButtonVisibleCss = "custom-dialog";
                    }

                    if (applicationId == 0)
                    {
                        SaveEditButton = Operation.Create;
                        userData.IsActive=true;
                    }
                    else
                    {
                        userData = selectedUserRecord ?? new UserDetailsData();
                        SaveEditButton = Operation.Update;
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
                }
                finally
                {
                    LoadingService.HideLoader();
                    StateHasChanged();
                }
            }

            if (!firstRender && ViewOnly != null)
            {
                userViewOnly = ViewOnly.Value == 1;
                StateHasChanged();
            }
        }
        protected async Task Save()
        {
            try
            {
                LoadingService.ShowLoader();
                userData.SystemChangedBy = UserIdFromSession;
                if (SaveEditButton == Operation.Create)
                {
                    userData.CreationDate = DateTime.UtcNow;
                    var response = await mowUserApi.Post(userData);
                    if (response.Success)
                    {
                        string successMessage = !string.IsNullOrWhiteSpace(response.SuccessMessage) ? response.SuccessMessage : ToastMessagesList.UserCreated.GetDescription();
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Success, successMessage));
                            GoBack();
                        });
                        return;
                    }
                    else
                    {
                        if (response.Payload < 1)
                        {
                            await InvokeAsync(() =>
                            {
                                TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateUser.GetDescription()));
                            });
                            return;
                        }
                        await InvokeAsync(() => TriggerToastMessage.Notify(new(ToastType.Danger, $"Error: failed.")));
                        logger.LogError("Failed to save user details.");
                    }
                }
                else if (SaveEditButton == Operation.Update)
                {
                    await UpdateUserData(userData);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while saving user details.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        protected async Task UpdateUserData(UserDetailsData userData)
        {
            try
            {
                LoadingService.ShowLoader();
                var result = await mowUserApi.UpdateUser(userData);
                if (result.Success)
                {
                    confirmationDialog!.Show();
                }
                else
                {
                    if (result.Payload < 1)
                    {
                        await InvokeAsync(() =>
                        {
                            TriggerToastMessage.Notify(new ToastMessage(ToastType.Warning, ToastMessagesList.DuplicateUser.GetDescription()));
                        });
                        return;
                    }
                    logger.LogError("Error Occurred in MealsOnWheels.SPA.Component KitchenBase |UserEmail:{Email}", "userEmail");
                    Navigation.NavigateTo(PageRouteTo.UserManagement.GetDescription());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Occurred while updating kitchen details.");
            }
            finally
            {
                LoadingService.HideLoader();
            }
        }
        protected void GoBack()
        {
            Navigation.NavigateTo(PageRouteTo.UserManagement.GetDescription());
        }
        protected void BackConfirmation()
        {
            confirmDialogRef?.Show();
        }
        protected void OnBackConfirmed(bool confirmed)
        {
            if (confirmed)
            {
                GoBack();
            }
        }
        protected void OnChangedRole(ChangeEventArgs e)
        {
            if (e.Value != null && long.TryParse(e.Value.ToString(), out long selectedId))
            {
                var owner = roleDataList.Find(x => x.RoleId == selectedId);
                userData.RoleId = owner?.RoleId;
            }
            StateHasChanged();
        }
        protected string newPassword = string.Empty;
        protected string confirmPassword = string.Empty;
        protected string passwordErrorMessage = string.Empty;
        protected string confirmPasswordErrorMessage = string.Empty;
        protected void ShowPasswordModal()
        {
            newPassword = confirmPassword = string.Empty;
            passwordErrorMessage = string.Empty;
            confirmPasswordErrorMessage = string.Empty;
            showPasswordModal = true;
        }
        protected void CancelPasswordChange()
        {
            showPasswordModal = false;
        }
        protected void ChangePassword()
        {
            passwordErrorMessage = string.Empty;
            confirmPasswordErrorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                passwordErrorMessage = "Please enter a new password and confirm it.";
                return;
            }

            if (newPassword != confirmPassword)
            {
                confirmPasswordErrorMessage = "New password and confirm password do not match.";
                return;
            }
            if (!IsValidPassword(newPassword))
            {
                passwordErrorMessage = ToastMessagesList.PasswordToast.GetDescription();
                return;
            }
            userData.Password = newPassword;
            showPasswordModal = false;
        }
        private static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 200)
                return false;
            int conditionsMet = 0;
            conditionsMet += password.Any(char.IsLower) switch { true => 1, false => 0 };
            conditionsMet += password.Any(char.IsUpper) switch { true => 1, false => 0 };
            conditionsMet += password.Any(char.IsDigit) switch { true => 1, false => 0 };
            conditionsMet += password.Any(c => !char.IsLetterOrDigit(c)) switch { true => 1, false => 0 };
            return conditionsMet >= 2;
        }
    }
}
