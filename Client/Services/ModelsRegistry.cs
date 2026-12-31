using Shared.Models.UIComponentModels; 
using NYK_Blazor_Frontend.Components.Admin;

namespace NYK_Blazor_Frontend
{
    public static class ModelsRegistry
    {

        public static readonly List<ModuleDefinition> Modules = new()
        {
            Organisations.OrganisationViewModel,
            Units.UnitViewModel,
            Users.UsersViewModel,
            Roles.UserRoleViewModel,
            MenuMaster.MenuViewModel,
            PrivilegesMaster.PrivilegesViewModel
        };

        public static ModuleDefinition? GetModule(string Id) => 
            Modules.FirstOrDefault(module => module.Id == Id);

    }
}
