using MudBlazor.Services;
using NYK_Blazor_Frontend;
using NYK_Blazor_Frontend.Components;
using NYK_Blazor_Frontend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddScoped<IApiService, ApiService>();
builder.Services.AddScoped<UserSession>();

builder.Services.AddHttpClient<IApiService, ApiService>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!));

builder.Services.AddMudServices();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapGet("/", () => Results.Redirect("/login"));

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
