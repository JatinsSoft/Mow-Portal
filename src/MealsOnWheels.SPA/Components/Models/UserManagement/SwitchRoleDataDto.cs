using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class SwitchRoleDataDto : BaseData
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public long RoleId { get; set; }
    }
}