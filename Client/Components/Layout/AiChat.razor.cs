using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using NYK_Blazor_Frontend.Services;

namespace NYK_Blazor_Frontend.Components.Layout
{
    partial class AiChat : IAsyncDisposable
    {
        [Inject] private IApiService Api { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;
        private bool isAiChatOpen;
        private bool shouldScrollToLatest;
        private string aiPrompt = string.Empty;
        private readonly List<ChatMessage> aiChatMessages = new();
        private ElementReference chatMessagesElement;
        private IJSObjectReference? aiChatModule;

        private void ToggleAiChat()
        {
            isAiChatOpen = !isAiChatOpen;
            shouldScrollToLatest = isAiChatOpen;
        }

        private async Task SendAiMessage()
        {
            var message = aiPrompt.Trim();
            if (message.Length == 0)
            {
                return;
            }

            aiChatMessages.Add(new ChatMessage(message, IsUser: true));
            shouldScrollToLatest = true;
            aiPrompt = string.Empty;

            try
            {
                var response = await Api.PostAsync<string, string>("Api/AI/Ask", message);
                aiChatMessages.Add(new ChatMessage(
                    response.Message ?? "No response was returned.",
                    IsUser: false));
                shouldScrollToLatest = true;
            }
            catch (Exception Error)
            {
                LogHelper.Out(Error.Message);
                aiChatMessages.Add(new ChatMessage(
                    "Sorry, I couldn't get a response. Please try again.",
                    IsUser: false));
                shouldScrollToLatest = true;
            }

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                aiChatModule = await JS.InvokeAsync<IJSObjectReference>(
                    "import",
                    "./js/aiChat.js");
            }

            if (isAiChatOpen && shouldScrollToLatest && aiChatModule is not null)
            {
                await aiChatModule.InvokeVoidAsync("scrollToLatest", chatMessagesElement);
                shouldScrollToLatest = false;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (aiChatModule is not null)
            {
                try
                {
                    await aiChatModule.DisposeAsync();
                }
                catch (JSDisconnectedException)
                {
                }
            }
        }

        private sealed record ChatMessage(string Text, bool IsUser);
    }
}