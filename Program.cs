using FRAPASA_C_shap;
using FRAPASA_C_shap.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 🔹 App state
builder.Services.AddSingleton<AppState>();

var app = builder.Build();

// 🔹 Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map the root App component (App.razor must be at project root)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
