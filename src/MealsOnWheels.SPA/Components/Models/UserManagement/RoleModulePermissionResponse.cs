using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;
using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class RoleModulePermissionResponse : BaseData
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = null!;
        public ICollection<ModuleDataDto> Modules { get; set; } = null!;
    }
}