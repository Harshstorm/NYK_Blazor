using Shared.Models;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Admin
{
    public partial class Units
    {
        public static ModuleDefinition UnitViewModel = new()
        {
                Id = "units",
                Name = "Unit",
                Description = "Manage units records and their details.",
                PluralName = "Units",
                Schema = typeof(Unit),
                DataFields = new()
                {
                   new() { Key = nameof(Unit.Id), ShowInGrid = false, ShowInForm = false },
                   new() { Key = nameof(Unit.UnitCode), Label = "UNIT CODE", ShowInForm = false },
                   new() { Key = nameof(Unit.OrgName), Label = "ORGANISATION", Required = true, ShowInGrid = true, ShowInForm = false },
                   new() { Key = nameof(Unit.UnitName), Label = "UNIT", Placeholder = "Full unit name", Required = true, ShowInGrid = true },
                   new() { Key = nameof(Unit.AddressL1), Label = "ADDRESS LINE 1", Placeholder = "Street / Area", ShowInGrid = false },
                   new() { Key = nameof(Unit.AddressL2), Label = "ADDRESS LINE 2", Placeholder = "Landmark / Near", ShowInGrid = false },
                   new() { Key = nameof(Unit.Country), Label = "COUNTRY", Placeholder = "Country"},
                   new() { Key = nameof(Unit.State), Label = "STATE", Placeholder = "State"},
                   new() { Key = nameof(Unit.City), Label = "CITY", Placeholder = "City", ShowInGrid = false },
                   new() { Key = nameof(Unit.Pincode), Label = "PINCODE", Placeholder = "6-digit pin", ShowInGrid = false, ShowInForm = false },
                   new() { Key = nameof(Unit.Remarks), Label = "REMARKS", Placeholder = "Enter your Remarks", ShowInGrid = false, ShowInForm = false },
                },
                Cruds = new()
                {
                   List = "GET_UNITS",
                   Create = "CREATE_UNIT",
                   Update = "UPDATE_UNIT",
                   Delete = "DELETE_UNIT"
                },
                Endpoint = "Api/Units/Unit_CRUD"
        };
    }
}
