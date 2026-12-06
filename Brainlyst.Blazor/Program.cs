
using Brainlyst.Blazor.Components;
using Brainlyst.Blazor.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// APPLICATION SERVICES
// ==========================================

builder.Services.AddSingleton<GoalService>();
builder.Services.AddSingleton<TaskService>();

// ==========================================
// AI CHAT SERVICE
// ==========================================

builder.Services.AddHttpClient<AIChatService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5201/");
});

// ==========================================
// DOCUMENT ASSISTANT HTTP CLIENT
// ==========================================

builder.Services.AddHttpClient();

// ==========================================
// AUTHENTICATION SERVICE
// ==========================================

builder.Services.AddHttpClient("BrainlystAPI", client =>
{
    client.BaseAddress = new Uri("http://localhost:5201/");
});

builder.Services.AddScoped<AuthService>();

// ==========================================
// QUEST PDF LICENSE
// ==========================================

QuestPDF.Settings.License = LicenseType.Community;

// ==========================================
// BLAZOR CONFIGURATION
// ==========================================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// ==========================================
// MIDDLEWARE
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
