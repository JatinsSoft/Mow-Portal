namespace MealsOnWheels.SPA.Components.Models.Dashboard
{
    public class DashboardRequestFilter
    {
        public int AuditTypeId { get; set; } = 0;
        public int VendorId { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public int RoleId { get; set; } = 0;
        public bool IsIrmUser { get; set; } = false;
        public bool IsManagerUser { get; set; } = false;
        public bool IsTeamMemberUser { get; set; } = false;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
    }
}
