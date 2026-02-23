namespace MealsOnWheels.SPA.Services
{
    public interface IPermissionService
    {
        bool GetPermissions(string Permission, string ModuleSectionName);
    }
}