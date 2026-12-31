using Microsoft.AspNetCore.Components;
using NYK_Blazor_Frontend.Services;
using Client;
using Shared.Models;
using Shared.Models.Admin;
using Shared.Models.UIComponentModels;

namespace NYK_Blazor_Frontend.Components.Admin
{

    partial class PrivilegesMaster
    {
        [Inject] private IApiService Api { get; set; } = default!;
        public string SelectedRole { get; set; } = "";
        public List<UserRoles> Roles = [];
        public List<Menu> Modules = [];
        public string RolesLoadingError { get; private set; } = "";
        public string ModulesLoadingError { get; private set; } = "";
        public string SaveSuccessMessage { get; private set; } = "";
        public bool IsSavingModules { get; private set; }
        public int AssignedModuleCount => Modules.Count(module => module.Assigned == 1);
        public static ModuleDefinition PrivilegesViewModel = new()
        {
            Id = "privileges",
            Name = "Privilege",
            Description = "",
            PluralName = "Privileges",
            Schema = typeof(Roles_Modules),
            Layout = 4,
            Page = typeof(PrivilegesMaster),
            DataFields = new()
        {
           new() { Key = nameof(Roles_Modules.Id), ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Roles_Modules.RoleId), ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Roles_Modules.UnitId), ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Roles_Modules.ModuleId), ShowInGrid = false, ShowInForm = false },
        },
            Cruds = new()
            {
                List = "GET_MODULES",
                GetById = "GET_MODULE_BY_ID",
                Create = "CREATE_MODULE",
                Update = "UPDATE_MODULE",
                Delete = "DELETE_MODULE",
            },
            Endpoint = "Api/Menus/Menus_CRUD"
        };
        protected override async Task OnInitializedAsync()
        {
            RolesLoadingError = "";

            try
            {
                var payload = new UserRoles { Mode = "GET_USERROLES" };
                var response = await Api.PostAsync<UserRoles, UserRoles>(
                    "api/UserRoles/UserRoles_CRUD", payload);

                if (response.Success == true && response.Data is not null)
                {
                    Roles = response.Data;
                }
                else
                {
                    RolesLoadingError = $"Error loading roles: {response.Message ?? "The role list could not be loaded."}";
                }
            }
            catch (Exception error)
            {
                RolesLoadingError = $"Error loading roles: {error.Message}";
            }
        }

        private async Task HandleRoleChanged(string Role)
        {
            SaveSuccessMessage = "";

            if (String.IsNullOrEmpty(Role))
            {
                Modules = [];
                ModulesLoadingError = "";
                IsSavingModules = false;
                return;
            }

            ModulesLoadingError = "";

            try
            {
                var selectedRole = Roles.FirstOrDefault(role =>
                    string.Equals(role.Role, Role, StringComparison.OrdinalIgnoreCase));

                if (selectedRole?.Id is null)
                {
                    Modules = [];
                    ModulesLoadingError = "Error loading modules: The selected role could not be identified.";
                    return;
                }


                await LoadModulesAsync(selectedRole.Id.Value);
            }
            catch (Exception error)
            {
                Modules = [];
                ModulesLoadingError = $"Error loading modules: {error.Message}";
            }
        }

        private async Task LoadModulesAsync(Guid roleId)
        {
            ModulesLoadingError = "";

            var payload = new Menu
            {
                Mode = "GET_MODULES",
                RoleId = roleId
            };
            var response = await Api.PostAsync<Menu, Menu>(
                "Api/Menus/Menus_CRUD", payload);

            if (response.Success == true)
            {
                // LogHelper.Out(response.Data);

                Modules = response.Data ?? [];
            }
            else
            {
                Modules = [];
                ModulesLoadingError = $"Error loading modules: {response.Message ?? "The module list could not be loaded."}";
            }
        }

        private void ToggleModule(Menu module)
        {
            SaveSuccessMessage = "";
            module.Assigned = module.Assigned == 1 ? 0 : 1;
        }

        private void ToggleModuleFromKeyboard(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs args, Menu module)
        {
            if (args.Key is "Enter" or " ")
            {
                ToggleModule(module);
            }
        }

        private async Task SaveChangesAsync()
        {
            if (string.IsNullOrWhiteSpace(SelectedRole) || IsSavingModules)
            {
                return;
            }

            var selectedRole = Roles.FirstOrDefault(role =>
                string.Equals(role.Role, SelectedRole, StringComparison.OrdinalIgnoreCase));

            if (selectedRole?.Id is null)
            {
                ModulesLoadingError = "Error loading modules: The selected role could not be identified.";
                return;
            }

            IsSavingModules = true;
            ModulesLoadingError = "";
            SaveSuccessMessage = "";

            try
            {
                var assignments = Modules
                    .Where(module => module.Assigned == 1)
                    .Select(module => new RoleModuleItem
                    {
                        RoleId = selectedRole.Id.Value,
                        ModuleId = module.Id.Value
                    })
                    .ToList();

                var payload = new Menu
                {
                    Mode = "ASSIGN_MODULES",
                    RoleId = selectedRole.Id,
                    Modules = assignments
                };
                
                var response = await Api.PostAsync<Menu, Menu>(
                    "Api/Menus/Menus_CRUD", payload);

                if (response.Success == true)
                {
                    await LoadModulesAsync(selectedRole.Id.Value);
                    if (string.IsNullOrWhiteSpace(ModulesLoadingError))
                    {
                        SaveSuccessMessage = "Module permissions saved successfully.";
                    }
                }
                else
                {
                    ModulesLoadingError = $"Error saving modules: {response.Message ?? "The module permissions could not be saved."}";
                }
            }
            catch (Exception error)
            {
                ModulesLoadingError = $"Error saving modules: {error.Message}";
            }
            finally
            {
                IsSavingModules = false;
            }
        }

        private async Task CancelChangesAsync()
        {
            SaveSuccessMessage = "";

            if (string.IsNullOrWhiteSpace(SelectedRole))
            {
                Modules = [];
                ModulesLoadingError = "";
                return;
            }

            var selectedRole = Roles.FirstOrDefault(role =>
                string.Equals(role.Role, SelectedRole, StringComparison.OrdinalIgnoreCase));

            if (selectedRole?.Id is null)
            {
                Modules = [];
                ModulesLoadingError = "Error loading modules: The selected role could not be identified.";
                return;
            }

            await LoadModulesAsync(selectedRole.Id.Value);
        }

    }
}