using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using MudBlazor;
using NYK_Blazor_Frontend.Services;
using NYK_Blazor_Frontend.Components.Dialogs;
using Shared.Models;
using Shared.Models.Admin;

namespace NYK_Blazor_Frontend.Components.Layout
{
    public partial class MainLayout : IAsyncDisposable
    {
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] IDialogService DialogService { get; set; } = default!;
        [Inject] private IApiService Api { get; set; } = default!;
        [Inject] private ProtectedLocalStorage Storage { get; set; } = default!;
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;
       [Inject] private UserSession Session { get; set; } = default!;
        public User? ActiveUser => Session.ActiveUser;
        private bool isLoggingOut;
        private bool isSessionDialogShown;
        private Guid ActiveOrgId
        {
            get
            {
                var routeOrgId = Navigation.ToBaseRelativePath(Navigation.Uri)
                    .Split('/', StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();

                if (Guid.TryParse(routeOrgId, out var orgId))
                    return orgId;

                return ShortGuid.TryDecode(routeOrgId, out orgId)
                    ? orgId
                    : ActiveUser?.OrgId ?? Guid.Empty;
            }
        }

        private IJSObjectReference? storageEventsModule;
        private DotNetObjectReference<MainLayout>? dotNetReference;

        private async Task Logout()
        {
            if (isLoggingOut)
            {
                return;
            }

            isLoggingOut = true;

            try
            {
                await Storage.DeleteAsync("authToken");
            }
            finally
            {
                isLoggingOut = false;
                Navigation.NavigateTo("/login", forceLoad: true);
            }
        }

        private async Task FetchUserSession()
        {
            try
            {
                var response = await Api.GetAsync<User>("Api/Auth/FetchSession");

                if (response.Success == true)
                {
                    Session.Set(response.Data?.FirstOrDefault());
                }
                else
                {
                    Session.Set(null);

                    var token = await Storage.GetAsync<string>("authToken");
                    var hasToken = token.Success && !string.IsNullOrWhiteSpace(token.Value);
                    var isActiveElsewhere = string.Equals(
                        response.Message,
                        "Session Active Elsewhere",
                        StringComparison.OrdinalIgnoreCase);
                    var isUnauthorized = response.Message?.StartsWith(
                        "Server returned 401 ",
                        StringComparison.OrdinalIgnoreCase) == true;

                    var content = isActiveElsewhere || (!hasToken && isUnauthorized)
                        ? SessionDialogContent.SignedOut
                        : hasToken && isUnauthorized
                            ? SessionDialogContent.Expired
                            : null;

                    if (content is not null)
                    {
                        await Storage.DeleteAsync("authToken");
                        await ShowSessionDialog(content);
                    }
                }

            }
            catch (Exception error)
            {
                Session.Set(null);
                LogHelper.Out(error, "Failed to fetch user session");
            }
        }
        protected override async Task OnInitializedAsync()
        {
            Navigation.LocationChanged += OnLocationChanged;
               var routeOrgId = Navigation.ToBaseRelativePath(Navigation.Uri)
                    .Split('/', StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();

            Session.SetOrgId(ShortGuid.Decode(routeOrgId));
            await FetchUserSession();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender)
            {
                return;
            }

            storageEventsModule = await JSRuntime.InvokeAsync<IJSObjectReference>(
                "import",
                "./js/sessionStorageEvents.js");
            dotNetReference = DotNetObjectReference.Create(this);
            await storageEventsModule.InvokeVoidAsync(
                "watchAuthTokenRemoval",
                dotNetReference);
        }

        private async Task ShowSessionDialog(SessionDialogContent content)
        {
            if (isSessionDialogShown)
            {
                return;
            }

            isSessionDialogShown = true;
            var parameters = new DialogParameters<SessionStatusDialog>
            {
                { dialog => dialog.Content, content }
            };

            await DialogService.ShowAsync<SessionStatusDialog>(
                parameters,
                new DialogOptions
                {
                    BackdropClick = false,
                    CloseOnEscapeKey = false,
                    CloseOnNavigation = false
                });
        }

        [JSInvokable]
        public Task OnAuthTokenRemoved() =>
            InvokeAsync(() => ShowSessionDialog(SessionDialogContent.SignedOut));

        private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
        {
            await InvokeAsync(FetchUserSession);
        }

        public async ValueTask DisposeAsync()
        {
            Navigation.LocationChanged -= OnLocationChanged;

            try
            {
                if (storageEventsModule is not null)
                {
                    await storageEventsModule.InvokeVoidAsync("stopWatchingAuthTokenRemoval");
                    await storageEventsModule.DisposeAsync();
                }
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                dotNetReference?.Dispose();
            }
        }

    }

}