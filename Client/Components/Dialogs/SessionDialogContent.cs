using MudBlazor;

namespace NYK_Blazor_Frontend.Components.Dialogs;

public sealed record SessionDialogContent(
    string Eyebrow,
    string Title,
    string Message,
    string Note,
    string Icon)
{
    public static SessionDialogContent Expired { get; } = new(
        "SESSION ENDED",
        "Your session has expired",
        "For your security, your sign-in session is no longer active. Sign in again to continue where you left off.",
        "Sign in again to securely access your workspace.",
        Icons.Material.Rounded.LockClock);

    public static SessionDialogContent SignedOut { get; } = new(
        "ACCESS ENDED",
        "You have been logged out",
        "Your session ended because you logged out in another tab or signed in elsewhere. Log in again to continue here.",
        "Sign in again to securely access your workspace.",
        Icons.Material.Rounded.Logout);
}
