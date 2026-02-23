using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;
using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class UserData : BaseData
    {
        [Required(ErrorMessage = "Employee code is required.")]
        public string EmployeeCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ProfilePhotoPath { get; set; } = string.Empty;
        public bool MFA { get; set; } = false;
        public int? VendorId { get; set; }
        public bool IsInternalUser { get; set; } = false;
    }
}