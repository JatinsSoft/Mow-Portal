using MealsOnWheels.SPA.Components.Models.UserManagement;
using MealsOnWheels.SPA.Middlewares;
using Newtonsoft.Json;

namespace MealsOnWheels.SPA.Services
{
    public class PermissionService(SessionService SessionServiceObj) : IPermissionService
    {
        public bool GetPermissions(string Permission, string ModuleSectionName)
        {
            var UserPermission = SessionServiceObj.GetSessionValue("UserPermission");
            if (!string.IsNullOrEmpty(UserPermission))
            {
                var UserPermissionList = JsonConvert.DeserializeObject<RoleModulePermissionResponse>(UserPermission);
                if (UserPermissionList != null && UserPermissionList.Modules != null && UserPermissionList.Modules.Count > 0)
                {
                    var UserWorkingModules = UserPermissionList.Modules.Where(x => x.Name.Equals(ModuleSectionName, StringComparison.CurrentCultureIgnoreCase)).ToList();

                    return UserWorkingModules.SelectMany(x => x.Permissions).Any(x => x.Name == Permission);
                }
            }
            return false;
        }
    }
}
