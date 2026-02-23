using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class PermissionDataDto : BaseData
    {
        public string Name { get; set; } = null!;
        public int ModulePermissionId { get; set; } = 0!;
        public bool IsPermissionSelected { get; set; } = false!;
    }
}