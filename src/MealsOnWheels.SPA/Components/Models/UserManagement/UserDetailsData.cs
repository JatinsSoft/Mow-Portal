namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class UserDetailsData
    {
        public long Id { get; set; }
        public string? FullName { get; set; }
        public long? UserId { get; set; }
        public string? Email { get; set; }
        public long? RoleId { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? Password { get; set; }
        public long? SystemChangedBy { get; set; }
        public string? SsoEmail { get; set; }
    }
}
