using Fluxor;
using MesserDemo.Components;
using MesserDemo.Services;
using Microsoft.AspNetCore.Authorization;
using AntDesign;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAntDesign();

builder.Services.AddScoped<DashboardStateService>();
builder.Services.AddScoped<IMarketDataService, FakeMarketDataService>();

// Add authorization services
builder.Services.AddAuthentication("DemoAuth")
    .AddScheme<DemoAuthenticationSchemeOptions, DemoAuthenticationHandler>("DemoAuth", null);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
    .AddPolicy("EditorOrAdmin", policy => policy.RequireRole("Editor").RequireRole("Admin"))
    .AddPolicy("PremiumUsers", policy => policy.RequireClaim("subscription", "premium"))
    .AddPolicy("MinimumAge18", policy => policy.RequireClaim("age", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30+"));

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddFluxor(o => o
      .ScanAssemblies(typeof(Program).Assembly));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
