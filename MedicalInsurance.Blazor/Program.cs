using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Authorization;
using MedicalInsurance.Blazor;
using MedicalInsurance.Blazor.Auth;
using MedicalInsurance.Blazor.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Configure Logging
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers(); // Required for CultureController

// Read from appsettings.json
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7182/";

// Register LocalStorageService
builder.Services.AddScoped<LocalStorageService>();

// Register the API HttpClient as a scoped service
// This prevents IHttpClientFactory from sharing handlers between users
// and avoids the "statically rendered" IJSRuntime exception in Blazor Server
builder.Services.AddScoped(sp =>
{
    var localStorage = sp.GetRequiredService<LocalStorageService>();
    var handler = new JwtAuthorizationMessageHandler(localStorage)
    {
        InnerHandler = new HttpClientHandler()
    };
    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

builder.Services.AddScoped<MedicalInsurance.Blazor.Services.AuthService>();
builder.Services.AddScoped<MedicalInsurance.Blazor.Services.HospitalService>();
builder.Services.AddScoped<MedicalInsurance.Blazor.Services.ReportApiClientService>();
builder.Services.AddScoped<MedicalInsurance.Blazor.Services.SettlementApiClientService>();
builder.Services.AddScoped<MedicalInsurance.Blazor.Services.PolicyManagementApiClientService>();
builder.Services.AddScoped<MedicalInsurance.Blazor.Services.ToastService>();

builder.Services.AddAuthenticationCore();
builder.Services.AddAuthorizationCore();

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/login";
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();

var supportedCultures = new[] { "en-US", "es-ES" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers(); // Map the CultureController

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
