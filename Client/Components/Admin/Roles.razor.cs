using Shared.Models;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Admin
{
    public partial class Roles
    {
        public static ModuleDefinition UserRoleViewModel = new()
        {
                Id = "roles",
                Name = "Role",
                Description = "Manage roles records and their details.",
                PluralName = "Roles",
                Schema = typeof(UserRoles),
                DataFields = new()
                {
                   new() { Key = nameof(UserRoles.Id), ShowInGrid = false, ShowInForm = false },
                   new() { Key = nameof(UserRoles.UnitId), ShowInGrid = false, ShowInForm = false },
                   new() { Key = nameof(UserRoles.Role), Placeholder = "Enter role name", Label = "Role"},
                   new() { Key = nameof(UserRoles.CreatedBy), Label = "Created By", ShowInForm = false},
                },
                Cruds = new()
                {
                   List = "GET_USERROLES",
                   Create = "CREATE_USERROLE",
                   Update = "UPDATE_USERROLE",
                   Delete = "DELETE_USERROLE"  
                },
                Endpoint = "Api/UserRoles/UserRoles_CRUD"
        };
    }
}
