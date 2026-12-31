using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using Client;
using NYK_Blazor_Frontend.Services;
using Shared.Models.UIComponentModels;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.ModuleGrid;

public partial class ModuleGrid
{
    [Inject] private IApiService Api { get; set; } = default!;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] public IDialogService DialogService { get; set; } = default!;

    [Parameter] public string OrgId { get; set; } = string.Empty;
    [Parameter] public string ModuleId { get; set; } = "";

    [Inject] private UserSession Session {get; set;} = default!;
    public User? ActiveUser => Session.ActiveUser; 

    public ModuleDefinition? ActiveModule;
    private List<Dictionary<string, JsonElement>> Rows = new();
    private Dictionary<string, string?>? formValues;
    private Dictionary<string, JsonElement>? editingRecord;
    private string searchText = "";
    private string? error;
    private bool isLoading;
    private bool isSaving;
    private bool isOrgIdValid;

    private IEnumerable<Dictionary<string, JsonElement>> FilteredRows =>
        string.IsNullOrWhiteSpace(searchText)
            ? Rows
            : Rows.Where(row => row.Values.Any(value =>
                value.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase)));

    protected override async Task OnParametersSetAsync()
    {
        if (!Guid.TryParse(OrgId, out var organisationId) &&
            !ShortGuid.TryDecode(OrgId, out organisationId))
        {
            isOrgIdValid = false;
            ActiveModule = null;
            Rows.Clear();
            isLoading = false;
            return;
        }

        isOrgIdValid = true;
        ActiveModule = ModelsRegistry.GetModule(ModuleId);
        formValues = null;
        editingRecord = null;
        searchText = "";

        await LoadRowsAsync();
    }

    public async Task LoadRowsAsync()
    {
        error = null;

        if (ActiveModule is null)
            return;

        if (string.IsNullOrWhiteSpace(ActiveModule.Endpoint) ||
            string.IsNullOrWhiteSpace(ActiveModule.Cruds?.List))
        {
            error = "This module is missing list configuration.";
            return;
        }

        isLoading = true;

        var response = await Api.PostAsync<object, Dictionary<string, JsonElement>>(
            ActiveModule.Endpoint,
            new
            {
                Mode = ActiveModule.Cruds.List,
                UnitId = ActiveUser?.UnitId,
                OrgId = ActiveUser?.OrgId
            });
        isLoading = false;

        if (response.Success == true)
        {
            Rows = response.Data?
                .Select(row => new Dictionary<string, JsonElement>(row, StringComparer.OrdinalIgnoreCase))
                .ToList() ?? new();
        }

        else
        {
            error = response.Message ?? $"Could not load {ActiveModule.PluralName}.";
        }
    }

    private async Task Create()
    {
        editingRecord = null;
        formValues = ActiveModule!.DataFields
            .Where(field => field.ShowInForm)
            .ToDictionary(field => field.Key, _ => (string?)null, StringComparer.OrdinalIgnoreCase);

        var Parameters = new DialogParameters<ModuleDialog>
    {
        {m => m.ActiveModule, ActiveModule },
        {m => m.FormValues, formValues },
        {m => m.ActionType, "Create" },
        {m => m.UnitId, ActiveUser?.UnitId },
    };

        var dialog = await DialogService.ShowAsync<ModuleDialog>
      (
          $"Create {ActiveModule!.Name}",
          Parameters,
          new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true }
      );


        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
        {
            await LoadRowsAsync();
            StateHasChanged();
        }

    }

    private async Task Edit(Dictionary<string, JsonElement> row)
    {
        editingRecord = row;
        formValues = ActiveModule!.DataFields
            .ToDictionary(
                field => field.Key,
                field => (string?)GridHelper.GetCellValue(row, field.Key),
                StringComparer.OrdinalIgnoreCase);

        var Parameters = new DialogParameters<ModuleDialog>
        {
            {m => m.ActiveModule, ActiveModule},
            {m => m.FormValues, formValues},
            {m => m.ActionType, "Update"},
            {m => m.UnitId, ActiveUser?.UnitId},
        };

        var dialog = await DialogService.ShowAsync<ModuleDialog>
        (
            $"Update {ActiveModule!.Name}",
            Parameters,
            new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true }
        );

        var result = await dialog.Result;

        if (result is not null && !result.Canceled)
        {
            await LoadRowsAsync();
            StateHasChanged();
        }
    }

    private async Task SaveAsync()
    {
        if (ActiveModule?.Cruds is null || formValues is null)
            return;

        var mode = editingRecord is null ? ActiveModule.Cruds.Create : ActiveModule.Cruds.Update;
        if (string.IsNullOrWhiteSpace(mode))
        {
            error = $"The {ActiveModule.Name} save operation is not configured.";
            return;
        }

        var payload = editingRecord is null
            ? new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            : editingRecord.ToDictionary(
                pair => pair.Key,
                pair => (object?)pair.Value,
                StringComparer.OrdinalIgnoreCase);

        foreach (var field in ActiveModule.DataFields.Where(field => field.ShowInForm))
            payload[field.Key] = formValues.GetValueOrDefault(field.Key);

        payload["Mode"] = mode;
        payload["UnitId"] = ActiveUser?.UnitId;
        payload["OrgId"] = ActiveUser?.OrgId;
        isSaving = true;
        var response = await Api.PostAsync<Dictionary<string, object?>, JsonElement>(
            ActiveModule.Endpoint, payload);
        isSaving = false;

        if (response.Success == true)
        {
            CancelEdit();
            await LoadRowsAsync();
        }
        else
        {
            error = response.Message ?? $"Could not save {ActiveModule.Name}.";
        }
    }

    private async Task DeleteAsync(Dictionary<string, JsonElement> row)
    {
        if (ActiveModule?.Cruds is null)
            return;

        if (string.IsNullOrWhiteSpace(ActiveModule.Cruds.Delete))
        {
            error = $"The {ActiveModule.Name} delete operation is not configured.";
            return;
        }

        if (!row.TryGetValue("Id", out var id) || id.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            error = "This record has no ID and cannot be deleted.";
            return;
        }

        var payload = new Dictionary<string, object?>
        {
            ["Mode"] = ActiveModule.Cruds.Delete,
            ["Id"] = id,
            ["UnitId"] = ActiveUser?.UnitId,
        };

        isSaving = true;
        var response = await Api.PostAsync<Dictionary<string, object?>, JsonElement>(
            ActiveModule.Endpoint, payload);
        isSaving = false;

        if (response.Success == true)
            await LoadRowsAsync();
        else
            error = response.Message ?? $"Could not delete the {ActiveModule.Name.ToLowerInvariant()}.";
    }

    private static bool IsCodeField(string key) =>
        key.Contains("code", StringComparison.OrdinalIgnoreCase);

    private async Task Print() => await JS.InvokeVoidAsync("window.print");

    private void CancelEdit()
    {
        formValues = null;
        editingRecord = null;
    }
}
