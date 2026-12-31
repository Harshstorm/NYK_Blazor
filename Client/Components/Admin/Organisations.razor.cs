using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.JSInterop;
using NYK_Blazor_Frontend.Services;
using System.Diagnostics;
using Shared.Models;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Admin;

public partial class Organisations
{

    public static ModuleDefinition OrganisationViewModel = new()
    {
        Id = "organisations",
        Name = "Organisation",
        Description = "Manage organisation records and their details.",
        PluralName = "Organisations",
        Schema = typeof(Organisation),
        Layout = 4,
        DataFields = new()
        {
           new() { Key = nameof(Organisation.Id), ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Organisation.OrgCode), Label = "ORG CODE", Placeholder = "e.g. ORG001", ShowInForm = false },
           new() { Key = nameof(Organisation.OrgName), Label = "ORGANISATION", Placeholder = "Full organisation name", Required = true, ShowInGrid = true, Layout = 6 },
           new() { Key = nameof(Organisation.Email), Label = "EMAIL", Placeholder = "org@email.com", Required = true, Layout = 6 },
           new() { Key = nameof(Organisation.Mobile), Label = "MOBILE NO", Placeholder = "+91 98765 43210", Layout = 6 },
           new() { Key = nameof(Organisation.LandLine), Label = "LANDLINE NO", Placeholder = "0265-2345678", ShowInGrid = false, Layout = 6 },
           new() { Key = nameof(Organisation.AddressL1), Label = "ADDRESS LINE 1", Placeholder = "Street / Area", ShowInGrid = false, Layout = 6 },
           new() { Key = nameof(Organisation.AddressL2), Label = "ADDRESS LINE 2", Placeholder = "Landmark / Near", ShowInGrid = false, Layout = 6 },
           new() { Key = nameof(Organisation.Country), Label = "COUNTRY", Placeholder = "Country", Layout = 4 },
           new() { Key = nameof(Organisation.State), Label = "STATE", Placeholder = "State", Layout = 4 },
           new() { Key = nameof(Organisation.City), Label = "CITY", Placeholder = "City", ShowInGrid = false, Layout = 4 },
           new() { Key = nameof(Organisation.Pincode), Label = "PINCODE", Placeholder = "6-digit pin", ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Organisation.GST), Label = "GST NO", Placeholder = "GST number",ShowInGrid = false, Layout = 6 },
           new() { Key = nameof(Organisation.Website), Label = "WEBSITE", Placeholder = "https://www.company.com", ShowInGrid = false, Layout = 6 },
           new() { Key = nameof(Organisation.HSN_Code), Label = "HSN CODE", Placeholder = "HSN code", ShowInGrid = false, Layout = 6 },
        },
        Cruds = new()
        {
           List = "GET_ORGANISATIONS",
           GetById = "GET_ORGANISATION_BY_ID",
           Create = "CREATE_ORGANISATION",
           Update = "UPDATE_ORGANISATION",
           Delete = "DELETE_ORGANISATION",
        },
        Endpoint = "Api/Organisations/Organisation_CRUD"
    };

}