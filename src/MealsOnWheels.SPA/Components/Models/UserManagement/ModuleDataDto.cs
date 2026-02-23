using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class ModuleDataDto : BaseData
    {
        public string Name { get; set; } = null!;
        public ICollection<PermissionDataDto> Permissions { get; set; } = null!;
    }
}