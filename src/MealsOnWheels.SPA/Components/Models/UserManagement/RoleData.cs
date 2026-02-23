using MealsOnWheels.SPA.Components.Models.Masters.Abstractions;

namespace MealsOnWheels.SPA.Components.Models.UserManagement
{
    public class RoleData : BaseData, IExtendedBaseData
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public long RoleId { get; set; }

        #region Interface Implementation
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public string? UpdatedByName { get; set; } = null!;
        public DateTime? UpdateOn { get; set; }
        #endregion
    }
}