using System.Text.Json;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using NYK_Blazor_Frontend;
using NYK_Blazor_Frontend.Services;
using Client;
using Shared.Models.UIComponentModels;

namespace NYK_Blazor_Frontend.Components.ModuleGrid;

public partial class ModuleDialog
{
    [CascadingParameter] IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject]
    private IApiService Api { get; set; } = default!;
    [Parameter] public ModuleDefinition ActiveModule { get; set; } = default!;
    [Parameter] public Dictionary<string, string> FormValues { get; set; } = new();
    [Parameter] public string ActionType { get; set; } = "Create";
    [Parameter] public Guid? UnitId { get; set; }
    [Parameter] public Guid? OrgId { get; set; }

    [Inject] UserSession Session { get; set; } = default!;
    private Guid? ActiveOrgId => Session.ActiveOrgId;

    private readonly Dictionary<string, List<SelectOption>> selectOptions = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> selectOptionErrors = new(StringComparer.OrdinalIgnoreCase);
    private MudForm form = default!;
    private void Cancel() => MudDialog.Cancel();

    protected override async Task OnInitializedAsync()
    {
        foreach (var field in ActiveModule.DataFields.Where(field =>
                     field.ShowInForm && string.Equals(field.Type, "Select", StringComparison.OrdinalIgnoreCase)))
        {
            if (field.Lookup is not null)
            {
                await LoadLookupOptionsAsync(field);
            }
            else if (field.Options is { Count: > 0 })
            {
                selectOptions[field.Key] = field.Options;
            }
            else
            {
                selectOptionErrors[field.Key] = $"No options are configured for {field.Label}.";
            }
        }
    }

    protected void FormValuesChanged(string key)
    {
        LogHelper.Out($"key");
    }

    private async Task LoadLookupOptionsAsync(DataFields field)
    {
        var lookup = field.Lookup;
        if (lookup is null ||
            string.IsNullOrWhiteSpace(lookup.ModuleKey) ||
            string.IsNullOrWhiteSpace(lookup.ValueKey) ||
            string.IsNullOrWhiteSpace(lookup.TextKey))
        {
            selectOptionErrors[field.Key] = $"Lookup configuration is incomplete for {field.Label}.";
            return;
        }

        var lookupModule = ModelsRegistry.GetModule(lookup.ModuleKey);
        var listMode = lookupModule?.Cruds?.List;
        if (lookupModule is null ||
            string.IsNullOrWhiteSpace(lookupModule.Endpoint) ||
            string.IsNullOrWhiteSpace(listMode))
        {
            selectOptionErrors[field.Key] = $"Lookup module '{lookup.ModuleKey}' is not configured.";
            return;
        }

        var response = await Api.PostAsync<object, Dictionary<string, JsonElement>>(
            lookupModule.Endpoint,
            new { Mode = listMode, UnitId, OrgId });

        if (response.Success != true || response.Data is null)
        {
            selectOptionErrors[field.Key] = response.Message ?? $"Could not load options for {field.Label}.";
            return;
        }

        var options = new List<SelectOption>();
        foreach (var row in response.Data)
        {
            if (!TryGetValueIgnoreCase(row, lookup.ValueKey, out var value) ||
                !TryGetValueIgnoreCase(row, lookup.TextKey, out var text))
            {
                selectOptionErrors[field.Key] =
                    $"The lookup response for {lookupModule.Name} is missing '{lookup.ValueKey}' or '{lookup.TextKey}'.";
                return;
            }

            if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                continue;

            var valueText = value.ToString();
            if (string.IsNullOrWhiteSpace(valueText))
                continue;

            var textValue = text.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
                ? string.Empty
                : text.ToString();
            options.Add(new SelectOption(valueText, textValue));
        }

        if (options.Count == 0)
        {
            selectOptionErrors[field.Key] = $"No options were returned for {field.Label}.";
            return;
        }

        selectOptions[field.Key] = options;
    }

    private static bool TryGetValueIgnoreCase(
        Dictionary<string, JsonElement> row,
        string key,
        out JsonElement value)
    {
        foreach (var pair in row)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                value = pair.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private async Task OnSubmit()
    {

        await form.ValidateAsync();
        if (!form.IsValid) return;

        var payload = FormValues.ToDictionary(
            pair => pair.Key,
            pair => (object?)pair.Value,
            StringComparer.OrdinalIgnoreCase);
            payload["UnitId"] = UnitId;
            payload["OrgId"] = ActiveOrgId;
            payload["Mode"] = ActionType == "Create"
            ? ActiveModule.Cruds?.Create
            : ActiveModule.Cruds?.Update;

        var response = await Api.PostAsync<Dictionary<string, object?>, JsonElement>(
            ActiveModule.Endpoint,
            payload);


        if (response.Success == true)
        {
            MudDialog.Close(DialogResult.Ok(true));
        }

    }
}