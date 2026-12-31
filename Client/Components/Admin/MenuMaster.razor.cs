using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.JSInterop;
using NYK_Blazor_Frontend.Services;
using System.Diagnostics;
using Shared.Models;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Admin;

public partial class MenuMaster
{

    public static ModuleDefinition MenuViewModel = new()
    {
        Id = "menus",
        Name = "Menu",
        Description = "Manage organisation records and their details.",
        PluralName = "Menus",
        Schema = typeof(Menu),
        Layout = 4,
        DataFields = new()
        {
           new() { Key = nameof(Menu.Id), ShowInGrid = false, ShowInForm = false },
           new() { Key = nameof(Menu.Name), Label = "NAME", Placeholder = "Enter Menu Name"},
           new() { Key = nameof(Menu.Description), Label = "DESCRIPTION", Placeholder = "Enter Menu Description"},
           new() { Key = nameof(Menu.Route), Label = "ROUTE", Placeholder = "Enter Menu Route" },
           new() { Key = nameof(Menu.Category), Label = "CATEGORY", Placeholder = "Select Menu Category",
                    Type = "Select",
                    Options = new()
                    {
                        new("Admin", "Admin"),
                        new("Masters", "Masters"),
                        new("Help", "Help"),
                        new("Settings", "Settings"),

                    },
                },
        },
        Cruds = new()
        {
            List = "GET_MODULES",
            GetById = "GET_MODULE_BY_ID",
            Create = "CREATE_MENU",
            Update = "UPDATE_MENU",
            Delete = "DELETE_MENU",
        },
        Endpoint = "Api/Menus/Menus_CRUD"
    };

}