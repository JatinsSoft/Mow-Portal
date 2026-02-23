namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class UserResponseData : UserData
    {
        public long UserId { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public ICollection<RoleData> Roles { get; set; } = null!;
    }
}