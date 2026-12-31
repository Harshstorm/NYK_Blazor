using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Mvc;
using MudBlazor;
using NYK_Blazor_Frontend.Services;
using NYK_Blazor_Frontend.Components.Dialogs;
using Shared.Models;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Auth;

public partial class Login
{
    [Inject] private ProtectedLocalStorage Storage { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    private User LoginFormValues { get; set; } = new();
    private MudForm LoginForm = default!;
    private bool showPassword = false;
    private bool isSubmitting;
    private string? errorMessage;

    private void TogglePasswordVisibility()
    {
        showPassword = !showPassword;
    }

    private async Task HandleLogin()
    {

        await LoginForm.ValidateAsync();
        if (!LoginForm.IsValid || isSubmitting)
        {
            return;
        }

        isSubmitting = true;
        errorMessage = null;

        try
        {
            var response = await Api.PostAsync<User, User>("Api/Auth/Login", LoginFormValues);

            if (response.Success != true || response.Token is null)
            {
                errorMessage = string.IsNullOrWhiteSpace(response.Message)
                  ? "Unable to sign in. Please check your credentials."
                  : response.Message;

                  return;
            }
            
            var user = response.Data?.FirstOrDefault();

            if (user?.Role != "Super" && user?.OrgId is not null)
            {
                await Storage.SetAsync("authToken", response.Token);
                Navigation.NavigateTo($"/{ShortGuid.Encode(user.OrgId.Value)}/app");
                return;
            }

            var organisations = await FetchOrganisations(user?.OrgId);
            if (organisations is null)
            {
                errorMessage = "Unable to load organisations. Please try signing in again.";
                return;
            }

            if (organisations.Count == 0)
            {
                errorMessage = "No organisations are available for this account.";
                return;
            }

            var parameters = new DialogParameters<OrganisationListDialog>
                {
                    { dialog => dialog.Organisations, organisations }
                };

            var dialog = await DialogService.ShowAsync<OrganisationListDialog>(
                parameters,
                new DialogOptions
                {
                    BackdropClick = true,
                    CloseOnEscapeKey = true,
                    CloseOnNavigation = true
                });
            var dialogResult = await dialog.Result;

            if(dialogResult is null || dialogResult.Canceled)
            {
                return;
            }

            if (dialogResult?.Data is not Guid selectedOrganisationId)
            {
                errorMessage = "The selected organisation is invalid. Please try again.";
                return;
            }

            await Storage.SetAsync("authToken", response.Token);
            var shortGuid = ShortGuid.Encode(selectedOrganisationId);
            Navigation.NavigateTo($"/{shortGuid}/app");
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private async Task<List<Organisation>?> FetchOrganisations(Guid? OrgId)
    {
        try
        {
            var response = await Api.PostAsync<Organisation, Organisation>("Api/Organisations/Organisation_CRUD", new Organisation
            {
                Mode = "GET_ORGANISATIONS",
                Id = OrgId
            });

            return response.Success == true
                ? response.Data
                : null;
        }
        catch (Exception Error)
        {
            LogHelper.Out(Error.Message);
            return null;
        }
    }
}