using Shared.Models;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Admin
{
    public partial class Users
    {
        public static ModuleDefinition UsersViewModel = new()
        {
            Id = "users",
            Name = "User",
            Description = "Manage users records and their details.",
            PluralName = "Users",
            Schema = typeof(User),
            DataFields = new()
            {
               new() { Key = nameof(User.Id), ShowInGrid = false, ShowInForm = false },
               new() { Key = nameof(User.RoleId),
                       Label = "SELECT ROLE",
                       Required = true,
                       ShowInGrid = false,
                       Type = "Select",
                       Layout = 6,
                       Lookup = new()
                       {
                           ModuleKey = "roles",
                           ValueKey = nameof(UserRoles.Id),
                           TextKey = nameof(UserRoles.Role)
                       }
                       },
               new() { Key = nameof(User.UserCode), Label = "CODE", Required = true, ShowInGrid = true, ShowInForm = false },
               new() { Key = nameof(User.UserName), Label = "NAME", Placeholder = "Your name", Required = true, ShowInGrid = true, ShowInForm = true },
               new() { Key = nameof(User.Role), Label = "ROLE", ShowInGrid = true, ShowInForm = false },
               new() { Key = nameof(User.Email), Label = "EMAIL", Placeholder = "e.g. example@mail.com", ShowInGrid = true, ShowInForm = true },
               new() { Key = nameof(User.PasswordHash), Label = "PASSWORD", Placeholder = "Set password", ShowInGrid = false },
               new() { Key = nameof(User.Status), Label = "STATUS",
                Type = "Select",
                Options = new()
                {
                    new("Active", "Active"),
                    new("Inactive", "Inactive")
                },
                Placeholder = "Active / Inactive", ShowInGrid = true, ShowInForm = true },
            },
            Cruds = new()
            {
               List = "GET_USERS_BY_UNIT",
               Create = "CREATE_USER",
               Update = "UPDATE_USER",
               Delete = "DELETE_USER"
            },
            Endpoint = "Api/Users/User_CRUD"
        };
    }
}